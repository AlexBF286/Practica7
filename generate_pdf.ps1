# Script para generar PDF del informe
# Requiere: .NET Framework con System.Drawing

param(
    [string]$HtmlFile = "Informe_Pruebas_Completo.html",
    [string]$OutputFile = "Informe_Pruebas.pdf"
)

Write-Host "Generando PDF del informe de pruebas..." -ForegroundColor Cyan
Write-Host "HTML de entrada: $HtmlFile" -ForegroundColor Gray
Write-Host "Salida PDF: $OutputFile" -ForegroundColor Gray

# Verificar que el archivo HTML existe
if (-not (Test-Path $HtmlFile)) {
    Write-Host "Error: No se encontró el archivo $HtmlFile" -ForegroundColor Red
    exit 1
}

try {
    # Crear una variable con el contenido HTML
    $htmlContent = Get-Content $HtmlFile -Raw

    # Crear el HTML temporal con mejoras para printing
    $tempHtml = [System.IO.Path]::GetTempFileName() + ".html"

    # Añadir CSS para impresión
    $printCss = @"
    <style>
        @media print {
            body { margin: 0; padding: 0; }
            .page-break { page-break-after: always; }
            .no-print { display: none; }
        }
    </style>
"@

    $fullHtml = $htmlContent -replace '</head>', "$printCss</head>"
    Set-Content -Path $tempHtml -Value $fullHtml

    Write-Host "Se ha generado la versión HTML del informe." -ForegroundColor Green
    Write-Host "Archivo: $HtmlFile" -ForegroundColor Green
    Write-Host "" -ForegroundColor Green
    Write-Host "Para convertir a PDF, puede:" -ForegroundColor Yellow
    Write-Host "1. Abrir en navegador: start $HtmlFile" -ForegroundColor Yellow
    Write-Host "2. Presionar Ctrl+P para imprimir" -ForegroundColor Yellow
    Write-Host "3. Seleccionar 'Guardar como PDF'" -ForegroundColor Yellow
    Write-Host "" -ForegroundColor Yellow

    # Alternativamente, si tiene wkhtmltopdf instalado
    $wkhtmltopdf = Get-Command wkhtmltopdf -ErrorAction SilentlyContinue
    if ($wkhtmltopdf) {
        Write-Host "Se detectó wkhtmltopdf instalado." -ForegroundColor Green
        Write-Host "Ejecutando conversión a PDF..." -ForegroundColor Cyan
        & wkhtmltopdf --enable-local-file-access $HtmlFile $OutputFile 2>$null

        if (Test-Path $OutputFile) {
            Write-Host "✅ PDF generado exitosamente: $OutputFile" -ForegroundColor Green
            exit 0
        }
    }

    # Limpiar archivo temporal
    if (Test-Path $tempHtml) {
        Remove-Item $tempHtml -Force
    }

}
catch {
    Write-Host "Error: $_" -ForegroundColor Red
    exit 1
}

Write-Host ""
