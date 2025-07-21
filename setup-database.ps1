# Database Setup Script for Epic Games Marketplace
# This script creates the database and user with proper permissions

param(
    [string]$AdminUser = "postgres",
    [string]$AdminPassword = "postgres"
)

# Load environment variables from .env file
if (Test-Path ".env") {
    Write-Host "🔧 Loading environment variables from .env file..." -ForegroundColor Yellow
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

Write-Host "🚀 Setting up Epic Games Marketplace Database" -ForegroundColor Green
Write-Host "=============================================" -ForegroundColor Green
Write-Host "Host: $DbHost" -ForegroundColor Cyan
Write-Host "Port: $DbPort" -ForegroundColor Cyan
Write-Host "Database: $Database" -ForegroundColor Cyan
Write-Host "User: $Username" -ForegroundColor Cyan

# Function to execute SQL commands as admin
function Invoke-AdminSqlCommand {
    param(
        [string]$Command,
        [string]$DatabaseName = "postgres"
    )
    
    $env:PGPASSWORD = $AdminPassword
    $result = psql -h $DbHost -p $DbPort -U $AdminUser -d $DatabaseName -c $Command 2>&1
    $env:PGPASSWORD = $null
    
    return $result
}

# Check if PostgreSQL is running
Write-Host "`n🔌 Testing PostgreSQL connection..." -ForegroundColor Yellow
try {
    $serverTest = Invoke-AdminSqlCommand "SELECT version();"
    if ($LASTEXITCODE -eq 0) {
        Write-Host "✅ PostgreSQL server is running" -ForegroundColor Green
    } else {
        Write-Host "❌ Cannot connect to PostgreSQL server" -ForegroundColor Red
        Write-Host "Error: $serverTest" -ForegroundColor Red
        exit 1
    }
} catch {
    Write-Host "❌ PostgreSQL connection failed: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}

# Create user if it doesn't exist
Write-Host "`n👤 Creating database user '$Username'..." -ForegroundColor Yellow
$userExists = Invoke-AdminSqlCommand "SELECT 1 FROM pg_roles WHERE rolname='$Username';"
if ($userExists -match "1") {
    Write-Host "⚠️ User '$Username' already exists, updating password..." -ForegroundColor Yellow
    $updateUser = Invoke-AdminSqlCommand "ALTER USER `"$Username`" WITH PASSWORD '$Password';"
    if ($LASTEXITCODE -eq 0) {
        Write-Host "✅ User password updated" -ForegroundColor Green
    } else {
        Write-Host "❌ Failed to update user password: $updateUser" -ForegroundColor Red
        exit 1
    }
} else {
    $createUser = Invoke-AdminSqlCommand "CREATE USER `"$Username`" WITH PASSWORD '$Password';"
    if ($LASTEXITCODE -eq 0) {
        Write-Host "✅ User '$Username' created successfully" -ForegroundColor Green
    } else {
        Write-Host "❌ Failed to create user: $createUser" -ForegroundColor Red
        exit 1
    }
}

# Drop database if it exists (to recreate with proper owner)
Write-Host "`n🗑️ Checking if database '$Database' exists..." -ForegroundColor Yellow
$dbExists = Invoke-AdminSqlCommand "SELECT 1 FROM pg_database WHERE datname='$Database';"
if ($dbExists -match "1") {
    Write-Host "⚠️ Database '$Database' exists, dropping to recreate with proper owner..." -ForegroundColor Yellow
    
    # Terminate connections to the database
    $terminateConnections = Invoke-AdminSqlCommand "SELECT pg_terminate_backend(pid) FROM pg_stat_activity WHERE datname = '$Database' AND pid <> pg_backend_pid();"
    
    $dropDb = Invoke-AdminSqlCommand "DROP DATABASE `"$Database`";"
    if ($LASTEXITCODE -eq 0) {
        Write-Host "✅ Database dropped successfully" -ForegroundColor Green
    } else {
        Write-Host "❌ Failed to drop database: $dropDb" -ForegroundColor Red
        exit 1
    }
}

# Create database with proper owner
Write-Host "`n🏗️ Creating database '$Database' with owner '$Username'..." -ForegroundColor Yellow
$createDb = Invoke-AdminSqlCommand "CREATE DATABASE `"$Database`" OWNER `"$Username`";"
if ($LASTEXITCODE -eq 0) {
    Write-Host "✅ Database '$Database' created successfully" -ForegroundColor Green
} else {
    Write-Host "❌ Failed to create database: $createDb" -ForegroundColor Red
    exit 1
}

# Grant all privileges
Write-Host "`n🔐 Granting privileges to user '$Username'..." -ForegroundColor Yellow
$grantPrivileges = Invoke-AdminSqlCommand "GRANT ALL PRIVILEGES ON DATABASE `"$Database`" TO `"$Username`";"
if ($LASTEXITCODE -eq 0) {
    Write-Host "✅ Privileges granted successfully" -ForegroundColor Green
} else {
    Write-Host "❌ Failed to grant privileges: $grantPrivileges" -ForegroundColor Red
    exit 1
}

# Test connection with new user
Write-Host "`n🧪 Testing connection with user '$Username'..." -ForegroundColor Yellow
$env:PGPASSWORD = $Password
$userTest = psql -h $DbHost -p $DbPort -U $Username -d $Database -c "SELECT current_database(), current_user;" 2>&1
$env:PGPASSWORD = $null

if ($LASTEXITCODE -eq 0) {
    Write-Host "✅ User connection test successful" -ForegroundColor Green
    Write-Host "Connection info:" -ForegroundColor Cyan
    $userTest | Where-Object { $_ -match "\|" } | ForEach-Object { Write-Host "  $_" -ForegroundColor White }
} else {
    Write-Host "❌ User connection test failed: $userTest" -ForegroundColor Red
    exit 1
}

Write-Host "`n🎉 Database setup completed successfully!" -ForegroundColor Green
Write-Host "You can now run: .\test-database-connection.ps1 -RunMigrations" -ForegroundColor Cyan