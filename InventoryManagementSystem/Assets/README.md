# SKLADUSHKI — Ресурсы

## Создание иконки icon.ico

Для создания иконки из SVG:

### Вариант 1: Онлайн-конвертер (рекомендуется)
1. Откройте https://convertio.co/svg-ico/
2. Загрузите файл `icon.svg`
3. Конвертируйте в ICO
4. Скачайте и сохраните как `icon.ico` в эту папку

### Вариант 2: ImageMagick
```powershell
# Установка
winget install ImageMagick.ImageMagick

# Конвертация
magick convert icon.svg -define icon:auto-resize=256,128,64,48,32,16 icon.ico
```

### Вариант 3: GIMP
1. Откройте icon.svg в GIMP
2. Экспортируйте как .ico с размерами 16, 32, 48, 64, 128, 256

## Цвета бренда SKLADUSHKI

- **Primary:** #9C27B0 (Purple)
- **Secondary:** #673AB7 (Deep Purple)
- **Light:** #E1BEE7 (Purple Light)

## Файлы

- `icon.svg` — исходная векторная иконка
- `icon.ico` — иконка для Windows (нужно создать)
- `logo.xaml` — ресурсы для XAML
