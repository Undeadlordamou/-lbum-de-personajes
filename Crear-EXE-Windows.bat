@echo off
cd /d "%~dp0"
echo Restaurando dependencias...
dotnet restore
if errorlevel 1 (
  echo ERROR: No se pudieron restaurar las dependencias.
  pause
  exit /b 1
)
echo Creando version Windows x64...
dotnet publish AlbumPersonajesEXE.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true
if errorlevel 1 (
  echo ERROR: No se pudo compilar.
  pause
  exit /b 1
)
echo.
echo EXE creado en:
echo bin\Release\net8.0-windows\win-x64\publish\
pause
