@echo off
REM Genera la carpeta "publish" con el programa autocontenido (incluye .NET).
REM Ejecutar desde la carpeta Instalador. Despues abrir AguasPueblo.iss en Inno Setup y compilar (F9).
cd /d "%~dp0"
if exist publish rmdir /s /q publish
dotnet publish "..\AguasPueblo.WPF\AguasPueblo.WPF.csproj" -c Release -r win-x64 --self-contained true -o publish
if errorlevel 1 (
  echo.
  echo ERROR: no se pudo publicar. Revise los mensajes de arriba.
  pause
  exit /b 1
)
echo.
echo Listo. Ahora abra AguasPueblo.iss con Inno Setup y presione F9 para compilar el instalador.
pause
