# Instalador de Agua para el Pueblo

Se crea con **Inno Setup** (https://jrsoftware.org/isdl.php).

## Cómo generar el instalador
1. Doble clic en `Publicar.bat` (genera la carpeta `publish` con el programa y el .NET incluido).
2. Abrir `AguasPueblo.iss` con Inno Setup y presionar **F9** (Compilar).
3. El instalador queda en `Instalador\salida\Instalador_Agua_para_el_Pueblo.exe`.

## Qué hace el instalador
- Copia el programa a `C:\Program Files\Agua para el Pueblo` y crea los accesos directos.
- Pide el servidor de SQL Server (por defecto `.\SQLEXPRESS`) y prueba la conexión.
- Crea la base `Aguas_para_el_Pueblo2`, las tablas y procedimientos, y los datos iniciales
  (usuario Gerente `gerente@aguaspueblo.com`, contraseña inicial `Admin2026*`).
- Si la base ya existe, no toca sus datos: solo agrega los objetos nuevos.
- Crea `AguasPueblo.WPF.exe.config` con la cadena de conexión elegida.
- Crea la carpeta `C:\Respaldos\AguasPueblo` para los respaldos.
- Al desinstalar no se borra la base de datos.

## Requisito
SQL Server Express (o SQL Server) instalado en el equipo o accesible en la red.

## Archivos
- `sql/01_Esquema.sql`: esquema generado a partir de `BaseDeDatos/Aguas_para_el_Pueblo_FINAL.sql`
  (sin el bloque que crea la base con rutas fijas).
- `sql/02_Datos_iniciales.sql`: configuración inicial y Gerente.
