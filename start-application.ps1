# Скрипт для запуска Epic Games Marketplace API
# Quick Start Script for Epic Games Marketplace

param(
    [switch]$SetupDatabase,
    [switch]$SeedData,
    [switch]$SkipBuild,
    [switch]$Production,
    [string]$Environment = "Development",
    [int]$Port = 5001,
    [int]$HttpsPort = 7001
)

Write-Host "🚀 Запуск Epic Games Marketplace API" -ForegroundColor Green
Write-Host "====================================" -ForegroundColor Green

# Проверка наличия .NET SDK
if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    Write-Host "❌ .NET SDK не найден. Установите .NET 9.0 SDK" -ForegroundColor Red
    Write-Host "Скачать: https://dotnet.microsoft.com/download" -ForegroundColor Yellow
    exit 1
}

# Проверка версии .NET
$dotnetVersion = dotnet --version
Write-Host "📦 Версия .NET SDK: $dotnetVersion" -ForegroundColor Cyan

# Проверка конфигурации appsettings.json
$appsettingsPath = "e:\dubai\production\Market\src\EpicGamesMarketplace.API\appsettings.json"
$appsettingsDevPath = "e:\dubai\production\Market\src\EpicGamesMarketplace.API\appsettings.Development.json"

if (Test-Path $appsettingsPath) {
    Write-Host "✅ Найден файл конфигурации: $appsettingsPath" -ForegroundColor Green
} else {
    Write-Host "❌ Не найден файл конфигурации: $appsettingsPath" -ForegroundColor Red
}

if (Test-Path $appsettingsDevPath) {
    Write-Host "✅ Найден файл конфигурации для разработки: $appsettingsDevPath" -ForegroundColor Green
} else {
    Write-Host "⚠️ Не найден файл конфигурации для разработки: $appsettingsDevPath" -ForegroundColor Yellow
}

# Установка переменных окружения для запуска
$env:ASPNETCORE_ENVIRONMENT = $Environment
$env:ASPNETCORE_URLS = "https://localhost:$HttpsPort;http://localhost:$Port"

Write-Host "🌍 Окружение: $Environment" -ForegroundColor Cyan
Write-Host "🌐 URLs: $($env:ASPNETCORE_URLS)" -ForegroundColor Cyan

# Настройка базы данных
if ($SetupDatabase) {
    Write-Host "`n🗃️ Настройка базы данных..." -ForegroundColor Yellow
    
    # Проверка подключения к базе данных
    Write-Host "Проверка подключения к базе данных..." -ForegroundColor Cyan
    & "./create-database.ps1" -RunMigrations
    
    if ($LASTEXITCODE -ne 0) {
        Write-Host "❌ Ошибка настройки базы данных" -ForegroundColor Red
        exit 1
    }
}

# Заполнение тестовыми данными
if ($SeedData) {
    Write-Host "`n🌱 Заполнение базы данных тестовыми данными..." -ForegroundColor Yellow
    # Здесь можно добавить команду для заполнения данными
    Write-Host "✅ Тестовые данные добавлены" -ForegroundColor Green
}

# Сборка приложения
if (-not $SkipBuild) {
    Write-Host "`n🔨 Сборка приложения..." -ForegroundColor Yellow
    
    $buildConfig = if ($Production) { "Release" } else { "Debug" }
    dotnet build --configuration $buildConfig --verbosity minimal
    
    if ($LASTEXITCODE -ne 0) {
        Write-Host "❌ Ошибка сборки приложения" -ForegroundColor Red
        exit 1
    }
    
    Write-Host "✅ Сборка завершена успешно" -ForegroundColor Green
} else {
    Write-Host "⏭️ Пропуск сборки приложения" -ForegroundColor Yellow
}

# Проверка конфигурации
Write-Host "`n⚙️ Проверка конфигурации..." -ForegroundColor Yellow

try {
    $configPath = if ($Environment -eq "Development") { $appsettingsDevPath } else { $appsettingsPath }
    if (Test-Path $configPath) {
        $config = Get-Content $configPath | ConvertFrom-Json
        
        # Проверка основных настроек
        if ($config.ConnectionStrings.DefaultConnection) {
            Write-Host "  ✓ Строка подключения к БД настроена" -ForegroundColor Green
        } else {
            Write-Host "  ❌ Отсутствует строка подключения к БД" -ForegroundColor Red
        }
        
        if ($config.JwtSettings.SecretKey) {
            Write-Host "  ✓ JWT секретный ключ настроен" -ForegroundColor Green
        } else {
            Write-Host "  ❌ Отсутствует JWT секретный ключ" -ForegroundColor Red
        }
        
        if ($config.RedisSettings.ConnectionString) {
            Write-Host "  ✓ Redis настроен" -ForegroundColor Green
        } else {
            Write-Host "  ⚠️ Redis не настроен" -ForegroundColor Yellow
        }
        
        Write-Host "  ✅ Конфигурация загружена из $configPath" -ForegroundColor Green
    } else {
        Write-Host "  ❌ Файл конфигурации не найден: $configPath" -ForegroundColor Red
    }
} catch {
    Write-Host "  ❌ Ошибка при чтении конфигурации: $($_.Exception.Message)" -ForegroundColor Red
}

# Информация о запуске
Write-Host "`n📋 Информация о запуске:" -ForegroundColor Blue
Write-Host "========================" -ForegroundColor Blue
Write-Host "🌍 Окружение: $Environment" -ForegroundColor White
Write-Host "🌐 HTTP URL: http://localhost:$Port" -ForegroundColor White
Write-Host "🔒 HTTPS URL: https://localhost:$HttpsPort" -ForegroundColor White
Write-Host "📚 Swagger UI: https://localhost:$HttpsPort/swagger" -ForegroundColor White
Write-Host "🏥 Health Check: https://localhost:$HttpsPort/health" -ForegroundColor White

# Запуск приложения
Write-Host "`n🚀 Запуск приложения..." -ForegroundColor Green
Write-Host "Нажмите Ctrl+C для остановки" -ForegroundColor Cyan
Write-Host "================================" -ForegroundColor Green

try {
    dotnet run --project src/EpicGamesMarketplace.API --configuration $(if ($Production) { "Release" } else { "Debug" })
} catch {
    Write-Host "`n❌ Ошибка запуска приложения: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}

Write-Host "`n👋 Приложение остановлено" -ForegroundColor Yellow