@echo off
REM Script para crear el ZIP final del proyecto
REM Excluye carpetas bin y obj

echo.
echo ========================================
echo Preparando entregable ZIP...
echo ========================================
echo.

setlocal enabledelayedexpansion

REM Obtener la fecha actual para el nombre del ZIP
for /f "tokens=2-4 delims=/ " %%a in ('date /t') do (set mydate=%%c%%a%%b)
set zipname=GestorTareas_Entrega_%mydate%.zip

echo Limpiando carpetas bin y obj...
for /d /r %%d in (bin obj) do if exist "%%d" rmdir /s /q "%%d" 2>nul

echo Carpetas a incluir:
echo   - Practica8/
echo   - Practica8.Tests/
echo.

echo Archivos a incluir:
echo   - Practica8.sln
echo   - README.md
echo   - INFORME_PRUEBAS.md
echo   - Informe_Pruebas_Completo.html
echo   - ENTREGA_FINAL.md
echo   - GenerarPDF.bat
echo   - generate_pdf.ps1
echo.

REM Verificar que 7-Zip o WinRAR está disponible
if exist "C:\Program Files\7-Zip\7z.exe" (
    echo Utilizando 7-Zip para crear el archivo...
    "C:\Program Files\7-Zip\7z.exe" a -x!bin -x!obj "%zipname%" ^
        Practica8 Practica8.Tests Practica8.sln *.md *.html *.bat *.ps1
    echo.
    echo ✅ ZIP creado: %zipname%
    goto :eof
)

if exist "C:\Program Files\WinRAR\WinRAR.exe" (
    echo Utilizando WinRAR para crear el archivo...
    "C:\Program Files\WinRAR\WinRAR.exe" a -ep1 -x*\bin -x*\obj "%zipname%" ^
        Practica8 Practica8.Tests Practica8.sln *.md *.html *.bat *.ps1
    echo.
    echo ✅ ZIP creado: %zipname%
    goto :eof
)

REM Si no hay compresor gráfico, intentar con PowerShell
echo Utilizando PowerShell para crear el archivo...
powershell -ExecutionPolicy Bypass -Command "Add-Type -AssemblyName System.IO.Compression.FileSystem; [System.IO.Compression.ZipFile]::CreateFromDirectory('.', '%zipname%')"

if exist "%zipname%" (
    echo ✅ ZIP creado: %zipname%
) else (
    echo ❌ Error al crear ZIP
)

echo.
pause
