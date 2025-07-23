# Quick Database Fix Script
# This script will clean up and properly set up the database

# Load configuration from appsettings.json
$appsettingsPath = "src/EpicGamesMarketplace.API/appsettings.Development.json"
$DbHost = "localhost"
$DbPort = "5432"
$Database = "EpicGamesMarketplace"
$Username = "postgres"
$Password = "hjhbnmkliop"

if (Test-Path $appsettingsPath) {
    try {
        $config = Get-Content $appsettingsPath | ConvertFrom-Json
        $connectionString = $config.ConnectionStrings.DefaultConnection
        
        # Parse PostgreSQL connection string
        if ($connectionString -match "Host=([^;]+)") { $DbHost = $matches[1] }
        if ($connectionString -match "Port=([^;]+)") { $DbPort = $matches[1] }
        if ($connectionString -match "Database=([^;]+)") { $Database = $matches[1] }
        if ($connectionString -match "Username=([^;]+)") { $Username = $matches[1] }
        if ($connectionString -match "Password=([^;]+)") { $Password = $matches[1] }
    }
    catch {
        Write-Host "❌ Error reading appsettings.json, using defaults" -ForegroundColor Red
    }
}

Write-Host "🔧 Database Cleanup and Setup" -ForegroundColor Green
Write-Host "=============================" -ForegroundColor Green

# Function to run SQL as postgres user (assuming no password or trust auth)
function Invoke-PostgresCommand {
    param([string]$Command, [string]$DatabaseName = "postgres")
    
    # Try without password first (trust authentication)
    $result = psql -h $DbHost -p $DbPort -U postgres -d $DatabaseName -c $Command 2>&1
    return $result
}

# 1. List all databases to see what exists
Write-Host "`n📋 Listing existing databases..." -ForegroundColor Yellow
$databases = Invoke-PostgresCommand "SELECT datname FROM pg_database WHERE datistemplate = false;"
Write-Host "Existing databases:" -ForegroundColor Cyan
$databases | Where-Object { $_ -match "^\s*\w" -and $_ -notmatch "rows\)|datname" } | ForEach-Object { Write-Host "  $_" -ForegroundColor White }

# 2. Drop any existing databases with similar names
Write-Host "`n🗑️ Cleaning up existing databases..." -ForegroundColor Yellow
$databasesToDrop = @("epicgamesmarketplace", "EpicGamesMarketplace", "`"EpicGamesMarketplace`"")
foreach ($db in $databasesToDrop) {
    Write-Host "Attempting to drop database: $db" -ForegroundColor Gray
    $dropResult = Invoke-PostgresCommand "DROP DATABASE IF EXISTS $db;"
    if ($LASTEXITCODE -eq 0) {
        Write-Host "✅ Dropped database $db (if it existed)" -ForegroundColor Green
    }
}

# 3. Create or recreate the user
Write-Host "`n👤 Setting up user '$Username'..." -ForegroundColor Yellow
$dropUser = Invoke-PostgresCommand "DROP USER IF EXISTS `"$Username`";"
$createUser = Invoke-PostgresCommand "CREATE USER `"$Username`" WITH PASSWORD '$Password' CREATEDB;"
if ($LASTEXITCODE -eq 0) {
    Write-Host "✅ User '$Username' created with CREATEDB privilege" -ForegroundColor Green
} else {
    Write-Host "❌ Failed to create user: $createUser" -ForegroundColor Red
    exit 1
}

# 4. Create the database with the correct name and owner
Write-Host "`n🏗️ Creating database '$Database'..." -ForegroundColor Yellow
$createDb = Invoke-PostgresCommand "CREATE DATABASE `"$Database`" OWNER `"$Username`";"
if ($LASTEXITCODE -eq 0) {
    Write-Host "✅ Database '$Database' created successfully" -ForegroundColor Green
} else {
    Write-Host "❌ Failed to create database: $createDb" -ForegroundColor Red
    exit 1
}

# 5. Test connection with the new user
Write-Host "`n🧪 Testing connection with user '$Username'..." -ForegroundColor Yellow
$env:PGPASSWORD = $Password
$testConnection = psql -h $DbHost -p $DbPort -U $Username -d $Database -c "SELECT 'Connection successful!' as status, current_database(), current_user;" 2>&1
$env:PGPASSWORD = $null

if ($LASTEXITCODE -eq 0) {
    Write-Host "✅ Connection test successful!" -ForegroundColor Green
    $testConnection | Where-Object { $_ -match "\|" } | ForEach-Object { Write-Host "  $_" -ForegroundColor White }
} else {
    Write-Host "❌ Connection test failed: $testConnection" -ForegroundColor Red
    exit 1
}

Write-Host "`n🎉 Database setup completed!" -ForegroundColor Green
Write-Host "Now you can run: .\test-database-connection.ps1 -RunMigrations" -ForegroundColor Cyan