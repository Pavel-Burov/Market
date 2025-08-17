# Упрощенный скрипт для создания базы данных
# Автоматически определяет способ подключения к PostgreSQL

param(
    [switch]$RunMigrations,
    [switch]$SeedData
)

Write-Host "🚀 Быстрое создание базы данных Epic Games Marketplace" -ForegroundColor Green
Write-Host "====================================================" -ForegroundColor Green

# Путь к конфигурационному файлу
$appsettingsPath = "e:\dubai\production\Market\src\EpicGamesMarketplace.API\appsettings.json"

# Загрузка конфигурации
if (Test-Path $appsettingsPath) {
    Write-Host "🔧 Загрузка конфигурации..." -ForegroundColor Yellow
    try {
        $config = Get-Content $appsettingsPath | ConvertFrom-Json
        $connectionString = $config.ConnectionStrings.DefaultConnection
        
        # Парсинг строки подключения
        if ($connectionString -match "Password=([^;]+)") { 
            $password = $matches[1]
            Write-Host "✅ Пароль найден в конфигурации" -ForegroundColor Green
        } else {
            Write-Host "❌ Пароль не найден в конфигурации!" -ForegroundColor Red
            exit 1
        }
    }
    catch {
        Write-Host "❌ Ошибка чтения конфигурации: $($_.Exception.Message)" -ForegroundColor Red
        exit 1
    }
} else {
    Write-Host "❌ Файл конфигурации не найден: $appsettingsPath" -ForegroundColor Red
    exit 1
}

# Запуск основного скрипта с найденным паролем
Write-Host "🔄 Запуск создания базы данных..." -ForegroundColor Yellow

if ($RunMigrations -and $SeedData) {
    & ".\create-database.ps1" -AdminPassword $password -RunMigrations -SeedData
} elseif ($RunMigrations) {
    & ".\create-database.ps1" -AdminPassword $password -RunMigrations
} elseif ($SeedData) {
    & ".\create-database.ps1" -AdminPassword $password -SeedData
} else {
    & ".\create-database.ps1" -AdminPassword $password
}

if ($LASTEXITCODE -eq 0) {
    Write-Host "`n🎉 База данных успешно создана!" -ForegroundColor Green
    
    if ($SeedData) {
        Write-Host "`n👥 Созданы тестовые пользователи:" -ForegroundColor Yellow
        Write-Host "• admin@epicmarketplace.com / Admin123!" -ForegroundColor White
        Write-Host "• seller@epicmarketplace.com / Seller123!" -ForegroundColor White
        Write-Host "• buyer@epicmarketplace.com / Buyer123! (баланс: 100₽)" -ForegroundColor White
        Write-Host "• influencer@epicmarketplace.com / Influencer123! (комиссия: 5%)" -ForegroundColor White
        Write-Host "📋 Подробности в файле SEED_USERS.md" -ForegroundColor Cyan
    }
    
    Write-Host "`nТеперь можно запустить приложение: .\start-application.ps1" -ForegroundColor Cyan
} else {
    Write-Host "`n❌ Ошибка создания базы данных" -ForegroundColor Red
    exit 1
}