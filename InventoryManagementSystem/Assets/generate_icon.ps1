# Скрипт для генерации ICO файла из SVG
# Запустите в PowerShell от имени администратора

# Установка ImageMagick если не установлен
# winget install ImageMagick.ImageMagick

# Конвертация SVG в ICO (если ImageMagick установлен)
# magick convert icon.svg -define icon:auto-resize=256,128,64,48,32,16 icon.ico

# Альтернатива: Используйте онлайн конвертер
# https://convertio.co/svg-ico/
# https://cloudconvert.com/svg-to-ico

Write-Host "Для создания ICO файла:"
Write-Host "1. Откройте https://convertio.co/svg-ico/"
Write-Host "2. Загрузите icon.svg"
Write-Host "3. Скачайте icon.ico"
Write-Host "4. Поместите icon.ico в папку Assets"
Write-Host ""
Write-Host "Или установите ImageMagick и выполните:"
Write-Host "magick convert icon.svg -define icon:auto-resize=256,128,64,48,32,16 icon.ico"
