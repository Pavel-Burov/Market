# Единый скрипт для создания базы данных Epic Games Marketplace
# Использует конфигурацию из appsettings.json

param(
    [string]$AdminUser = "postgres",
    [string]$AdminPassword = "",
    [switch]$RunMigrations,
    [switch]$SeedData,
    [switch]$UseCurrentUser
)

# Путь к конфигурационному файлу
$appsettingsPath = "e:\dubai\production\Market\src\EpicGamesMarketplace.API\appsettings.json"

# Значения по умолчанию (будут перезаписаны из appsettings.json)
$DbHost = "localhost"
$DbPort = "5432"
$Database = "EpicGamesMarketplace"
$Username = "postgres"
$Password = ""

# Загрузка конфигурации из appsettings.json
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
        
        Write-Host "✅ Конфигурация загружена из appsettings.json" -ForegroundColor Green
    }
    catch {
        Write-Host "❌ Ошибка при чтении appsettings.json: $($_.Exception.Message)" -ForegroundColor Red
        Write-Host "⚠️ Используются параметры по умолчанию" -ForegroundColor Yellow
    }
} else {
    Write-Host "⚠️ Файл $appsettingsPath не найден. Используются параметры по умолчанию" -ForegroundColor Yellow
}

# Проверка, что пароль был загружен
if ([string]::IsNullOrEmpty($Password)) {
    Write-Host "❌ Пароль базы данных не найден в конфигурации!" -ForegroundColor Red
    Write-Host "Убедитесь, что файл $appsettingsPath содержит правильную строку подключения" -ForegroundColor Yellow
    exit 1
}

# Определение пароля администратора
if ([string]::IsNullOrEmpty($AdminPassword)) {
    if ($UseCurrentUser) {
        Write-Host "ℹ️ Используется текущий пользователь Windows для подключения к PostgreSQL" -ForegroundColor Cyan
    } else {
        Write-Host "⚠️ Пароль администратора не указан. Попробуем использовать пароль из конфигурации..." -ForegroundColor Yellow
        $AdminPassword = $Password
        $AdminUser = $Username
    }
}

Write-Host "`n🚀 Создание базы данных Epic Games Marketplace" -ForegroundColor Green
Write-Host "=============================================" -ForegroundColor Green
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

# Функция для выполнения SQL команд от имени администратора
function Invoke-AdminSqlCommand {
    param(
        [string]$Command,
        [string]$DatabaseName = "postgres"
    )
    
    if ($UseCurrentUser) {
        # Используем текущего пользователя Windows (trust authentication)
        $result = psql -h $DbHost -p $DbPort -U $AdminUser -d $DatabaseName -c $Command 2>&1
    } else {
        $env:PGPASSWORD = $AdminPassword
        $result = psql -h $DbHost -p $DbPort -U $AdminUser -d $DatabaseName -c $Command 2>&1
        $env:PGPASSWORD = $null
    }
    
    return $result
}

# Функция для выполнения SQL команд от имени пользователя
function Invoke-UserSqlCommand {
    param(
        [string]$Command,
        [string]$DatabaseName = $Database
    )
    
    $env:PGPASSWORD = $Password
    $result = psql -h $DbHost -p $DbPort -U $Username -d $DatabaseName -c $Command 2>&1
    $env:PGPASSWORD = $null
    
    return $result
}

# 1. Проверка подключения к серверу PostgreSQL
Write-Host "`n🔌 Проверка подключения к серверу PostgreSQL..." -ForegroundColor Yellow

# Попробуем разные способы подключения
$connectionSuccess = $false
$attempts = @()

# Попытка 1: С указанным паролем администратора
if (-not [string]::IsNullOrEmpty($AdminPassword) -and -not $UseCurrentUser) {
    Write-Host "Попытка подключения с пользователем '$AdminUser' и паролем..." -ForegroundColor Gray
    $serverTest = Invoke-AdminSqlCommand "SELECT version();"
    if ($LASTEXITCODE -eq 0) {
        $connectionSuccess = $true
        Write-Host "✅ Подключение успешно с пользователем '$AdminUser'" -ForegroundColor Green
    } else {
        $attempts += "Пользователь '$AdminUser' с паролем: $serverTest"
    }
}

# Попытка 2: Без пароля (trust authentication)
if (-not $connectionSuccess) {
    Write-Host "Попытка подключения без пароля (trust authentication)..." -ForegroundColor Gray
    $UseCurrentUser = $true
    $serverTest = Invoke-AdminSqlCommand "SELECT version();"
    if ($LASTEXITCODE -eq 0) {
        $connectionSuccess = $true
        Write-Host "✅ Подключение успешно без пароля (trust authentication)" -ForegroundColor Green
    } else {
        $attempts += "Trust authentication: $serverTest"
        $UseCurrentUser = $false
    }
}

# Попытка 3: С пользователем и паролем из конфигурации
if (-not $connectionSuccess -and $AdminUser -ne $Username) {
    Write-Host "Попытка подключения с пользователем из конфигурации '$Username'..." -ForegroundColor Gray
    $AdminUser = $Username
    $AdminPassword = $Password
    $serverTest = Invoke-AdminSqlCommand "SELECT version();"
    if ($LASTEXITCODE -eq 0) {
        $connectionSuccess = $true
        Write-Host "✅ Подключение успешно с пользователем '$Username'" -ForegroundColor Green
    } else {
        $attempts += "Пользователь '$Username': $serverTest"
    }
}

if (-not $connectionSuccess) {
    Write-Host "❌ Не удалось подключиться к серверу PostgreSQL" -ForegroundColor Red
    Write-Host "Попробованные варианты:" -ForegroundColor Yellow
    $attempts | ForEach-Object { Write-Host "  • $_" -ForegroundColor Gray }
    Write-Host "`nВозможные решения:" -ForegroundColor Cyan
    Write-Host "1. Убедитесь, что PostgreSQL запущен" -ForegroundColor White
    Write-Host "2. Проверьте настройки в pg_hba.conf" -ForegroundColor White
    Write-Host "3. Используйте правильный пароль: .\create-database.ps1 -AdminPassword 'your_password'" -ForegroundColor White
    Write-Host "4. Или используйте пользователя из конфигурации: .\create-database.ps1 -AdminUser '$Username' -AdminPassword '$Password'" -ForegroundColor White
    exit 1
}

$serverTest | Where-Object { $_ -match "PostgreSQL" } | ForEach-Object { Write-Host "  $_" -ForegroundColor White }

# 2. Завершение всех подключений к базе данных (если она существует)
Write-Host "`n🔄 Завершение активных подключений к базе данных..." -ForegroundColor Yellow
$terminateConnections = Invoke-AdminSqlCommand "SELECT pg_terminate_backend(pid) FROM pg_stat_activity WHERE datname = '$Database' AND pid <> pg_backend_pid();"

# 3. Удаление существующей базы данных (если существует)
Write-Host "`n🗑️ Удаление существующей базы данных '$Database' (если существует)..." -ForegroundColor Yellow
$dropDb = Invoke-AdminSqlCommand "DROP DATABASE IF EXISTS `"$Database`";"
if ($LASTEXITCODE -eq 0) {
    Write-Host "✅ База данных удалена (если существовала)" -ForegroundColor Green
} else {
    Write-Host "❌ Ошибка удаления базы данных: $dropDb" -ForegroundColor Red
}

# 4. Настройка пользователя (только если это не тот же пользователь, что и администратор)
if ($AdminUser -ne $Username) {
    Write-Host "`n👤 Настройка пользователя '$Username'..." -ForegroundColor Yellow
    $dropUser = Invoke-AdminSqlCommand "DROP USER IF EXISTS `"$Username`";"
    $createUser = Invoke-AdminSqlCommand "CREATE USER `"$Username`" WITH PASSWORD '$Password' CREATEDB SUPERUSER;"
    if ($LASTEXITCODE -eq 0) {
        Write-Host "✅ Пользователь '$Username' создан с правами CREATEDB и SUPERUSER" -ForegroundColor Green
    } else {
        Write-Host "❌ Ошибка создания пользователя: $createUser" -ForegroundColor Red
        exit 1
    }
} else {
    Write-Host "`n👤 Используется существующий пользователь '$Username'" -ForegroundColor Yellow
}

# 5. Создание базы данных
Write-Host "`n🏗️ Создание базы данных '$Database'..." -ForegroundColor Yellow
$createDb = Invoke-AdminSqlCommand "CREATE DATABASE `"$Database`" OWNER `"$Username`" ENCODING 'UTF8';"
if ($LASTEXITCODE -eq 0) {
    Write-Host "✅ База данных '$Database' создана успешно" -ForegroundColor Green
} else {
    Write-Host "❌ Ошибка создания базы данных: $createDb" -ForegroundColor Red
    exit 1
}

# 6. Предоставление всех привилегий пользователю
Write-Host "`n🔐 Предоставление привилегий пользователю '$Username'..." -ForegroundColor Yellow
$grantPrivileges = Invoke-AdminSqlCommand "GRANT ALL PRIVILEGES ON DATABASE `"$Database`" TO `"$Username`";"
if ($LASTEXITCODE -eq 0) {
    Write-Host "✅ Привилегии предоставлены успешно" -ForegroundColor Green
} else {
    Write-Host "❌ Ошибка предоставления привилегий: $grantPrivileges" -ForegroundColor Red
}

# 7. Тестирование подключения с новым пользователем
Write-Host "`n🧪 Тестирование подключения с пользователем '$Username'..." -ForegroundColor Yellow
$userTest = Invoke-UserSqlCommand "SELECT current_database(), current_user, version();"

if ($LASTEXITCODE -eq 0) {
    Write-Host "✅ Подключение пользователя успешно" -ForegroundColor Green
    Write-Host "Информация о подключении:" -ForegroundColor Cyan
    $userTest | Where-Object { $_ -match "\|" } | ForEach-Object { Write-Host "  $_" -ForegroundColor White }
} else {
    Write-Host "❌ Ошибка подключения пользователя: $userTest" -ForegroundColor Red
    exit 1
}

# 8. Применение миграций (если указан параметр)
if ($RunMigrations) {
    Write-Host "`n🔄 Применение миграций Entity Framework..." -ForegroundColor Yellow
    
    # Проверка наличия dotnet EF tools
    $efCheck = dotnet ef --version 2>&1
    if ($LASTEXITCODE -ne 0) {
        Write-Host "⚠️ EF Core tools не найдены. Установка..." -ForegroundColor Yellow
        dotnet tool install --global dotnet-ef
    }
    
    # Применение миграций
    dotnet ef database update --project src/EpicGamesMarketplace.Infrastructure --startup-project src/EpicGamesMarketplace.API
    if ($LASTEXITCODE -eq 0) {
        Write-Host "✅ Миграции применены успешно" -ForegroundColor Green
    } else {
        Write-Host "❌ Ошибка применения миграций" -ForegroundColor Red
        Write-Host "Проверьте, что проекты существуют и скомпилированы" -ForegroundColor Yellow
    }
}

# 9. Заполнение тестовыми данными (если указан параметр)
if ($SeedData) {
    Write-Host "`n🌱 Заполнение базы данных тестовыми данными..." -ForegroundColor Yellow
    Write-Host "Будут созданы следующие тестовые пользователи:" -ForegroundColor Cyan
    Write-Host "• admin@epicmarketplace.com / Admin123!" -ForegroundColor White
    Write-Host "• seller@epicmarketplace.com / Seller123!" -ForegroundColor White
    Write-Host "• buyer@epicmarketplace.com / Buyer123! (баланс: 100₽)" -ForegroundColor White
    Write-Host "• influencer@epicmarketplace.com / Influencer123! (комиссия: 5%)" -ForegroundColor White
    
    dotnet run --project src/EpicGamesMarketplace.API --seed-data
    if ($LASTEXITCODE -eq 0) {
        Write-Host "✅ Тестовые данные добавлены успешно" -ForegroundColor Green
        Write-Host "📋 Подробная информация в файле SEED_USERS.md" -ForegroundColor Cyan
    } else {
        Write-Host "❌ Ошибка добавления тестовых данных" -ForegroundColor Red
    }
}

# 10. Финальная проверка
Write-Host "`n📊 Финальная проверка базы данных..." -ForegroundColor Yellow
$finalCheck = Invoke-UserSqlCommand @"
SELECT 
    'Database created successfully!' as status,
    current_database() as database_name,
    current_user as connected_user,
    NOW() as timestamp;
"@

if ($LASTEXITCODE -eq 0) {
    Write-Host "✅ Финальная проверка успешна" -ForegroundColor Green
    $finalCheck | Where-Object { $_ -match "\|" } | ForEach-Object { Write-Host "  $_" -ForegroundColor White }
}

Write-Host "`n🎉 База данных создана и настроена успешно!" -ForegroundColor Green
Write-Host "=============================================" -ForegroundColor Green
Write-Host "💡 Полезные команды:" -ForegroundColor Magenta
Write-Host "• Создать БД с миграциями: .\create-database.ps1 -RunMigrations" -ForegroundColor White
Write-Host "• Создать БД с данными: .\create-database.ps1 -RunMigrations -SeedData" -ForegroundColor White
Write-Host "• Запустить приложение: dotnet run --project src/EpicGamesMarketplace.API" -ForegroundColor White

Write-Host "`n📋 Параметры подключения:" -ForegroundColor Cyan
Write-Host "Host: $DbHost" -ForegroundColor White
Write-Host "Port: $DbPort" -ForegroundColor White
Write-Host "Database: $Database" -ForegroundColor White
Write-Host "Username: $Username" -ForegroundColor White