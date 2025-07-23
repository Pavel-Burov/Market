# Скрипт для тестирования подключения к базе данных PostgreSQL
# Database Connection Test Script for Epic Games Marketplace

param(
    [string]$DbHost = $(if ($env:DB_HOST) { $env:DB_HOST } else { "localhost" }),
    [string]$DbPort = $(if ($env:DB_PORT) { $env:DB_PORT } else { "5432" }),
    [string]$Database = $(if ($env:DB_NAME) { $env:DB_NAME } else { "EpicGamesMarketplace" }),
    [string]$Username = $(if ($env:DB_USER) { $env:DB_USER } else { "postgres" }),
    [string]$Password = $(if ($env:DB_PASSWORD) { $env:DB_PASSWORD } else { "postgres" }),
    [switch]$CreateDatabase,
    [switch]$RunMigrations,
    [switch]$SeedData
)

# Загрузка конфигурации из appsettings.json
$appsettingsPath = "src/EpicGamesMarketplace.API/appsettings.Development.json"
if (Test-Path $appsettingsPath) {
    Write-Host "🔧 Загрузка конфигурации из $appsettingsPath..." -ForegroundColor Yellow
    try {
        $config = Get-Content $appsettingsPath | ConvertFrom-Json
        $connectionString = $config.ConnectionStrings.DefaultConnection
        
        # Парсинг строки подключения PostgreSQL
        if ($connectionString -match "Host=([^;]+)") { $DbHost = $matches[1] }
        if ($connectionString -match "Port=([^;]+)") { $DbPort = $matches[1] }
        if ($connectionString -match "Database=([^;]+)") { $Database = $matches[1] }
        if ($connectionString -match "Username=([^;]+)") { $Username = $matches[1] }
        if ($connectionString -match "Password=([^;]+)") { $Password = $matches[1] }
        
        Write-Host "  ✓ Конфигурация загружена из appsettings.json" -ForegroundColor Green
    }
    catch {
        Write-Host "  ❌ Ошибка при чтении appsettings.json: $($_.Exception.Message)" -ForegroundColor Red
        Write-Host "  ⚠️ Используются параметры по умолчанию" -ForegroundColor Yellow
    }
} else {
    Write-Host "⚠️ Файл $appsettingsPath не найден. Используются параметры по умолчанию" -ForegroundColor Yellow
}

Write-Host "`n🔍 Тестирование подключения к базе данных PostgreSQL" -ForegroundColor Green
Write-Host "=================================================" -ForegroundColor Green
Write-Host "Хост: $DbHost" -ForegroundColor Cyan
Write-Host "Порт: $DbPort" -ForegroundColor Cyan
Write-Host "База данных: $Database" -ForegroundColor Cyan
Write-Host "Пользователь: $Username" -ForegroundColor Cyan

# Проверка наличия psql
if (-not (Get-Command psql -ErrorAction SilentlyContinue)) {
    Write-Host "❌ PostgreSQL клиент (psql) не найден." -ForegroundColor Red
    Write-Host "Установите PostgreSQL или добавьте psql в PATH" -ForegroundColor Yellow
    Write-Host "Скачать: https://www.postgresql.org/download/" -ForegroundColor Yellow
    exit 1
}

# Функция для выполнения SQL команд
function Invoke-SqlCommand {
    param(
        [string]$Command,
        [string]$DatabaseName = "postgres"
    )
    
    $env:PGPASSWORD = $Password
    $result = psql -h $DbHost -p $DbPort -U $Username -d $DatabaseName -c $Command 2>&1
    $env:PGPASSWORD = $null
    
    return $result
}

# Тестирование подключения к серверу PostgreSQL
Write-Host "`n🔌 Тестирование подключения к серверу PostgreSQL..." -ForegroundColor Yellow

try {
    $serverTest = Invoke-SqlCommand "SELECT version();"
    if ($LASTEXITCODE -eq 0) {
        Write-Host "✅ Подключение к серверу PostgreSQL успешно" -ForegroundColor Green
        Write-Host "Версия PostgreSQL:" -ForegroundColor Cyan
        $serverTest | Where-Object { $_ -match "PostgreSQL" } | ForEach-Object { Write-Host "  $_" -ForegroundColor White }
    } else {
        Write-Host "❌ Не удалось подключиться к серверу PostgreSQL" -ForegroundColor Red
        Write-Host "Ошибка: $serverTest" -ForegroundColor Red
        exit 1
    }
} catch {
    Write-Host "❌ Ошибка подключения к серверу: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}

# Проверка существования базы данных
Write-Host "`n📊 Проверка существования базы данных '$Database'..." -ForegroundColor Yellow

$dbExists = Invoke-SqlCommand "SELECT 1 FROM pg_database WHERE datname='$Database';"
if ($dbExists -match "1") {
    Write-Host "✅ База данных '$Database' существует" -ForegroundColor Green
} else {
    Write-Host "⚠️ База данных '$Database' не существует" -ForegroundColor Yellow
    
    if ($CreateDatabase) {
        Write-Host "🔨 Создание базы данных '$Database'..." -ForegroundColor Yellow
        $createResult = Invoke-SqlCommand "CREATE DATABASE `"$Database`";"
        if ($LASTEXITCODE -eq 0) {
            Write-Host "✅ База данных '$Database' создана успешно" -ForegroundColor Green
        } else {
            Write-Host "❌ Ошибка создания базы данных: $createResult" -ForegroundColor Red
            exit 1
        }
    } else {
        Write-Host "Используйте параметр -CreateDatabase для создания базы данных" -ForegroundColor Cyan
        exit 1
    }
}

# Тестирование подключения к целевой базе данных
Write-Host "`n🎯 Тестирование подключения к базе данных '$Database'..." -ForegroundColor Yellow

try {
    $dbTest = Invoke-SqlCommand "SELECT current_database(), current_user, inet_server_addr(), inet_server_port();" $Database
    if ($LASTEXITCODE -eq 0) {
        Write-Host "✅ Подключение к базе данных '$Database' успешно" -ForegroundColor Green
        Write-Host "Информация о подключении:" -ForegroundColor Cyan
        $dbTest | Where-Object { $_ -match "\|" } | ForEach-Object { Write-Host "  $_" -ForegroundColor White }
    } else {
        Write-Host "❌ Не удалось подключиться к базе данных '$Database'" -ForegroundColor Red
        Write-Host "Ошибка: $dbTest" -ForegroundColor Red
        exit 1
    }
} catch {
    Write-Host "❌ Ошибка подключения к базе данных: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}

# Проверка таблиц миграций
Write-Host "`n📋 Проверка таблиц миграций..." -ForegroundColor Yellow

$migrationTable = Invoke-SqlCommand "SELECT EXISTS (SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = '__EFMigrationsHistory');" $Database
if ($migrationTable -match "t") {
    Write-Host "✅ Таблица миграций существует" -ForegroundColor Green
    
    # Показать примененные миграции
    $migrations = Invoke-SqlCommand "SELECT `"MigrationId`", `"ProductVersion`" FROM `"__EFMigrationsHistory`" ORDER BY `"MigrationId`";" $Database
    if ($migrations -match "\|") {
        Write-Host "Примененные миграции:" -ForegroundColor Cyan
        $migrations | Where-Object { $_ -match "\|" } | ForEach-Object { Write-Host "  $_" -ForegroundColor White }
    }
} else {
    Write-Host "⚠️ Таблица миграций не найдена" -ForegroundColor Yellow
    
    if ($RunMigrations) {
        Write-Host "🔄 Применение миграций..." -ForegroundColor Yellow
        dotnet ef database update --project src/EpicGamesMarketplace.Infrastructure --startup-project src/EpicGamesMarketplace.API
        if ($LASTEXITCODE -eq 0) {
            Write-Host "✅ Миграции применены успешно" -ForegroundColor Green
        } else {
            Write-Host "❌ Ошибка применения миграций" -ForegroundColor Red
            exit 1
        }
    } else {
        Write-Host "Используйте параметр -RunMigrations для применения миграций" -ForegroundColor Cyan
    }
}

# Проверка основных таблиц
Write-Host "`n🗃️ Проверка основных таблиц..." -ForegroundColor Yellow

$tables = @("Users", "AccountListings", "Purchases", "Transactions", "RefreshTokens")
$tableResults = @()

foreach ($table in $tables) {
    $tableExists = Invoke-SqlCommand "SELECT EXISTS (SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = '$table');" $Database
    if ($tableExists -match "t") {
        $count = Invoke-SqlCommand "SELECT COUNT(*) FROM `"$table`";" $Database
        $recordCount = ($count | Where-Object { $_ -match "^\s*\d+\s*$" }).Trim()
        $tableResults += [PSCustomObject]@{
            Table = $table
            Exists = "✅"
            Records = $recordCount
        }
    } else {
        $tableResults += [PSCustomObject]@{
            Table = $table
            Exists = "❌"
            Records = "N/A"
        }
    }
}

$tableResults | Format-Table -AutoSize

# Заполнение тестовыми данными
if ($SeedData) {
    Write-Host "`n🌱 Заполнение базы данных тестовыми данными..." -ForegroundColor Yellow
    dotnet run --project src/EpicGamesMarketplace.API --seed-data
    if ($LASTEXITCODE -eq 0) {
        Write-Host "✅ Тестовые данные добавлены успешно" -ForegroundColor Green
    } else {
        Write-Host "❌ Ошибка добавления тестовых данных" -ForegroundColor Red
    }
}

# Проверка производительности
Write-Host "`n⚡ Тест производительности базы данных..." -ForegroundColor Yellow

$performanceTest = @"
SELECT 
    'Connection Test' as test_name,
    NOW() as timestamp,
    version() as db_version,
    current_setting('max_connections') as max_connections,
    current_setting('shared_buffers') as shared_buffers
"@

$perfResult = Invoke-SqlCommand $performanceTest $Database
if ($LASTEXITCODE -eq 0) {
    Write-Host "✅ Тест производительности выполнен" -ForegroundColor Green
    $perfResult | Where-Object { $_ -match "\|" } | ForEach-Object { Write-Host "  $_" -ForegroundColor White }
}

Write-Host "`n📊 Сводка тестирования:" -ForegroundColor Green
Write-Host "======================" -ForegroundColor Green
Write-Host "✅ Подключение к серверу PostgreSQL: Успешно" -ForegroundColor Green
Write-Host "✅ Подключение к базе данных '$Database': Успешно" -ForegroundColor Green

$existingTables = ($tableResults | Where-Object { $_.Exists -eq "✅" }).Count
$totalTables = $tables.Count
Write-Host "📋 Таблицы: $existingTables/$totalTables найдено" -ForegroundColor Cyan

Write-Host "`n💡 Полезные команды:" -ForegroundColor Magenta
Write-Host "• Создать базу данных: ./test-database-connection.ps1 -CreateDatabase" -ForegroundColor White
Write-Host "• Применить миграции: ./test-database-connection.ps1 -RunMigrations" -ForegroundColor White
Write-Host "• Заполнить тестовыми данными: ./test-database-connection.ps1 -SeedData" -ForegroundColor White
Write-Host "• Полная настройка: ./test-database-connection.ps1 -CreateDatabase -RunMigrations -SeedData" -ForegroundColor White

Write-Host "`n🎉 Тестирование базы данных завершено!" -ForegroundColor Green