; =====================================================================
;  Instalador de "Agua para el Pueblo" (Inno Setup 6 o 7)
;  Antes de compilar este archivo, ejecute Publicar.bat (genera la carpeta publish).
; =====================================================================
#define MyAppName "Agua para el Pueblo"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "Universidad Católica de Honduras - Proyecto Agua para el Pueblo"
#define MyAppExeName "AguasPueblo.WPF.exe"
#define MyDatabase "Aguas_para_el_Pueblo2"

[Setup]
AppId={{75C860A8-7FCD-48C8-925A-E6138FDED3C6}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={autopf}\{#MyAppName}
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
OutputDir=salida
OutputBaseFilename=Instalador_Agua_para_el_Pueblo
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=admin
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
UninstallDisplayName={#MyAppName}
UninstallDisplayIcon={app}\{#MyAppExeName}

[Languages]
Name: "spanish"; MessagesFile: "compiler:Languages\Spanish.isl"

[Tasks]
Name: "desktopicon"; Description: "Crear un acceso directo en el escritorio"; GroupDescription: "Accesos directos:"

[Files]
; Programa (publicado como autocontenido: no necesita instalar .NET)
Source: "publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
; Scripts de la base de datos
Source: "sql\01_Esquema.sql"; DestDir: "{app}\BaseDeDatos"; Flags: ignoreversion
Source: "sql\02_Datos_iniciales.sql"; DestDir: "{app}\BaseDeDatos"; Flags: ignoreversion
Source: "..\BaseDeDatos\12_Dos_pasos.sql"; DestDir: "{app}\BaseDeDatos"; Flags: ignoreversion
Source: "..\BaseDeDatos\Respaldo_Generar.sql"; DestDir: "{app}\BaseDeDatos"; Flags: ignoreversion
Source: "..\BaseDeDatos\RespaldoyRestauracion.sql"; DestDir: "{app}\BaseDeDatos"; Flags: ignoreversion

[Dirs]
; Carpeta donde SQL Server guarda los respaldos generados desde el sistema
Name: "C:\Respaldos\AguasPueblo"; Permissions: everyone-modify

[Icons]
Name: "{autoprograms}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "Abrir {#MyAppName}"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
Type: files; Name: "{app}\AguasPueblo.WPF.exe.config"
Type: files; Name: "{app}\instalacion_bd.log"

[Code]
var
  PaginaServidor: TInputQueryWizardPage;
  RutaSqlcmd: String;
  Confiar: String;
  BaseCreada: Boolean;
  BaseLista: Boolean;

// ---------------------------------------------------------------- utilidades

function EjecutarCmd(const Parametros: String): Integer;
var
  Codigo: Integer;
begin
  Codigo := -1;
  if not Exec(ExpandConstant('{cmd}'), Parametros, '', SW_HIDE, ewWaitUntilTerminated, Codigo) then
  begin
    Codigo := -1;
  end;
  Result := Codigo;
end;

function Servidor: String;
begin
  Result := Trim(PaginaServidor.Values[0]);
end;

function RutaLog: String;
begin
  Result := ExpandConstant('{tmp}\instalacion_bd.log');
end;

// Ejecuta sqlcmd con la autenticación de Windows. Devuelve el código de salida (0 = bien).
function Sqlcmd(const Argumentos: String): Integer;
var
  Parametros: String;
begin
  Parametros := '/S /C ""' + RutaSqlcmd + '" -S "' + Servidor + '" -E -b ' + Confiar + Argumentos + ' >> "' + RutaLog + '" 2>&1"';
  Result := EjecutarCmd(Parametros);
end;

// ---------------------------------------------------------------- búsqueda de sqlcmd

function ExisteSqlcmd(const Ruta: String): Boolean;
begin
  Result := FileExists(Ruta);
end;

function BuscarSqlcmd: String;
var
  Version: Integer;
  Numero: String;
  Ruta: String;
begin
  Result := '';

  // 1) Si ya está en el PATH de Windows
  if EjecutarCmd('/S /C "sqlcmd -? >nul 2>&1"') = 0 then
  begin
    Result := 'sqlcmd';
    Exit;
  end;

  // 2) En las carpetas habituales de SQL Server (de la versión más nueva a la más vieja)
  for Version := 18 downto 11 do
  begin
    Numero := IntToStr(Version) + '0';

    Ruta := ExpandConstant('{commonpf64}') + '\Microsoft SQL Server\Client SDK\ODBC\' + Numero + '\Tools\Binn\SQLCMD.EXE';
    if ExisteSqlcmd(Ruta) then
    begin
      Result := Ruta;
      Exit;
    end;

    Ruta := ExpandConstant('{commonpf32}') + '\Microsoft SQL Server\Client SDK\ODBC\' + Numero + '\Tools\Binn\SQLCMD.EXE';
    if ExisteSqlcmd(Ruta) then
    begin
      Result := Ruta;
      Exit;
    end;

    Ruta := ExpandConstant('{commonpf64}') + '\Microsoft SQL Server\' + Numero + '\Tools\Binn\SQLCMD.EXE';
    if ExisteSqlcmd(Ruta) then
    begin
      Result := Ruta;
      Exit;
    end;

    Ruta := ExpandConstant('{commonpf32}') + '\Microsoft SQL Server\' + Numero + '\Tools\Binn\SQLCMD.EXE';
    if ExisteSqlcmd(Ruta) then
    begin
      Result := Ruta;
      Exit;
    end;
  end;
end;

// Prueba la conexión al servidor. Primero confiando en el certificado (-C) y, si esa
// versión de sqlcmd no lo entiende, sin ese parámetro.
function ProbarConexion: Boolean;
begin
  Result := False;

  Confiar := '-C ';
  if Sqlcmd('-Q "SELECT 1"') = 0 then
  begin
    Result := True;
    Exit;
  end;

  Confiar := '';
  if Sqlcmd('-Q "SELECT 1"') = 0 then
  begin
    Result := True;
  end;
end;

function ExisteBase: Boolean;
begin
  Result := (Sqlcmd('-Q "IF DB_ID(''{#MyDatabase}'') IS NULL RAISERROR(''no existe'',16,1)"') = 0);
end;

function EjecutarScript(const Nombre: String): Boolean;
var
  Ruta: String;
begin
  Ruta := ExpandConstant('{app}\BaseDeDatos\') + Nombre;
  Result := (Sqlcmd('-f 65001 -i "' + Ruta + '"') = 0);
end;

// ---------------------------------------------------------------- configuración de la app

procedure EscribirConfiguracion;
var
  Texto: String;
begin
  Texto := '<?xml version="1.0" encoding="utf-8" ?>' + #13#10 +
           '<configuration>' + #13#10 +
           '  <connectionStrings>' + #13#10 +
           '    <add name="AguasPueblo"' + #13#10 +
           '         connectionString="Server=' + Servidor + ';Database={#MyDatabase};Trusted_Connection=True;TrustServerCertificate=True;"' + #13#10 +
           '         providerName="Microsoft.Data.SqlClient" />' + #13#10 +
           '  </connectionStrings>' + #13#10 +
           '</configuration>' + #13#10;
  SaveStringToFile(ExpandConstant('{app}\AguasPueblo.WPF.exe.config'), Texto, False);
end;

// ---------------------------------------------------------------- asistente

procedure InitializeWizard;
begin
  PaginaServidor := CreateInputQueryPage(wpSelectDir,
    'Servidor de base de datos',
    'Conexión a SQL Server',
    'Escriba el servidor de SQL Server donde se creará la base de datos {#MyDatabase}. ' +
    'Para SQL Server Express en este equipo, deje el valor sugerido. ' +
    'Se usa la autenticación de Windows de la persona que instala.');
  PaginaServidor.Add('Servidor SQL:', False);
  PaginaServidor.Values[0] := '.\SQLEXPRESS';
  BaseCreada := False;
  BaseLista := False;
  Confiar := '-C ';
end;

function NextButtonClick(CurPageID: Integer): Boolean;
begin
  Result := True;

  if CurPageID = PaginaServidor.ID then
  begin
    if Servidor = '' then
    begin
      MsgBox('Escriba el nombre del servidor de SQL Server.', mbError, MB_OK);
      Result := False;
      Exit;
    end;

    RutaSqlcmd := BuscarSqlcmd;
    if RutaSqlcmd = '' then
    begin
      MsgBox('No se encontró la herramienta sqlcmd de SQL Server.' + #13#10 + #13#10 +
             'Instale SQL Server Express (o SQL Server Management Studio) y vuelva a ejecutar este instalador.',
             mbError, MB_OK);
      Result := False;
      Exit;
    end;

    DeleteFile(RutaLog);
    if not ProbarConexion then
    begin
      MsgBox('No se pudo conectar con el servidor "' + Servidor + '".' + #13#10 + #13#10 +
             'Verifique que SQL Server esté instalado y en ejecución, y que el nombre sea correcto ' +
             '(por ejemplo .\SQLEXPRESS o NOMBRE_EQUIPO\SQLEXPRESS).',
             mbError, MB_OK);
      Result := False;
    end;
  end;
end;

procedure PrepararBaseDeDatos;
begin
  BaseLista := False;
  BaseCreada := False;

  WizardForm.StatusLabel.Caption := 'Preparando la base de datos...';

  if ExisteBase then
  begin
    // La base ya existe: no se toca su información; solo se actualizan los objetos nuevos.
    BaseLista := True;
  end
  else
  begin
    if Sqlcmd('-Q "CREATE DATABASE [{#MyDatabase}]"') <> 0 then
    begin
      Exit;
    end;
    BaseCreada := True;

    WizardForm.StatusLabel.Caption := 'Creando las tablas y procedimientos...';
    if not EjecutarScript('01_Esquema.sql') then
    begin
      Exit;
    end;

    WizardForm.StatusLabel.Caption := 'Cargando los datos iniciales...';
    if not EjecutarScript('02_Datos_iniciales.sql') then
    begin
      Exit;
    end;
    BaseLista := True;
  end;

  WizardForm.StatusLabel.Caption := 'Configurando verificación en dos pasos y respaldos...';
  if not EjecutarScript('12_Dos_pasos.sql') then
  begin
    BaseLista := False;
    Exit;
  end;
  if not EjecutarScript('Respaldo_Generar.sql') then
  begin
    BaseLista := False;
    Exit;
  end;
end;

procedure CurStepChanged(CurStep: TSetupStep);
begin
  if CurStep = ssPostInstall then
  begin
    EscribirConfiguracion;
    PrepararBaseDeDatos;

    // Se guarda el registro de lo que hizo sqlcmd para poder revisar si algo falla.
    FileCopy(RutaLog, ExpandConstant('{app}\instalacion_bd.log'), False);

    if BaseLista then
    begin
      if BaseCreada then
      begin
        MsgBox('La base de datos se creó correctamente.' + #13#10 + #13#10 +
               'Usuario inicial: gerente@aguaspueblo.com' + #13#10 +
               'Contraseña inicial: Admin2026*' + #13#10 + #13#10 +
               'Al entrar por primera vez cambie esa contraseña en el módulo Usuarios.',
               mbInformation, MB_OK);
      end;
    end
    else
    begin
      MsgBox('El programa se instaló, pero la base de datos no se pudo preparar completamente.' + #13#10 + #13#10 +
             'Revise el archivo instalacion_bd.log en la carpeta de instalación o ejecute los scripts ' +
             'de la carpeta BaseDeDatos en SQL Server Management Studio.',
             mbError, MB_OK);
    end;
  end;
end;
