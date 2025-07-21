# Quick Database Fix Script
# This script will clean up and properly set up the database

# Load environment variables
if (Test-Path ".env") {
    Get-Content ".env" | ForEach-Object {
        if ($_ -match "^([^#][^=]+)=(.*)$") {
            $name = $matches[1].Trim()
            $value = $matches[2].Trim()
            [Environment]::SetEnvironmentVariable($name, $value, "Process")
        }
    }
}

$DbHost = $env:DB_HOST
$DbPort = $env:DB_PORT
$Database = $env:DB_NAME
$Username = $env:DB_USER
$Password = $env:DB_PASSWORD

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