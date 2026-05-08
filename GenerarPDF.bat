@echo off
REM Script para generar PDF del informe
echo.
echo ========================================
echo Generando Informe en PDF...
echo ========================================
echo.

REM Ir al directorio del proyecto
cd /d "%~dp0"

REM Intentar usar wkhtmltopdf si está disponible
wkhtmltopdf --version >nul 2>&1
if %errorlevel% equ 0 (
    echo Utilizando wkhtmltopdf para generar PDF...
    wkhtmltopdf --enable-local-file-access Informe_Pruebas_Completo.html Informe_Pruebas.pdf
    if %errorlevel% equ 0 (
        echo.
        echo ✅ PDF generado exitosamente: Informe_Pruebas.pdf
        goto :eof
    )
)

REM Si wkhtmltopdf no existe, intentar con PowerShell
echo Utilizando PowerShell para generar PDF...
powershell -ExecutionPolicy Bypass -File generate_pdf.ps1
if %errorlevel% equ 0 (
    echo.
    echo ✅ PDF generado exitosamente: Informe_Pruebas.pdf
    goto :eof
)

REM Si todo falla, simplemente copiar el HTML
echo.
echo ⚠️ No se encontró herramienta de conversión PDF.
echo Se ha generado la versión HTML del informe.
echo Puede abrir Informe_Pruebas_Completo.html en navegador e imprimir como PDF.
echo.

pause
