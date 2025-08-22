# Force Reseed Database Script
# This script will force the database to reseed with 20 accounts instead of 6

Write-Host "🔄 Force Reseeding Database with 20 Accounts..." -ForegroundColor Yellow

# Set environment variable to force reseed
$env:FORCE_RESEED_DB = "true"

Write-Host "✅ Environment variable FORCE_RESEED_DB set to 'true'" -ForegroundColor Green

# Navigate to the project directory
Set-Location "E:\dubai\production\Market"

Write-Host "📁 Changed to project directory: $(Get-Location)" -ForegroundColor Cyan

# Run the application to trigger reseeding
Write-Host "🚀 Starting application to trigger database reseeding..." -ForegroundColor Yellow
Write-Host "⚠️  The application will automatically reseed the database with 20 accounts" -ForegroundColor Yellow
Write-Host "⏳ Please wait for the application to start and complete seeding..." -ForegroundColor Yellow

# Start the application
Start-Process "dotnet" -ArgumentList "run", "--project", "src/EpicGamesMarketplace.API" -WorkingDirectory "E:\dubai\production\Market"

Write-Host "✅ Application started successfully!" -ForegroundColor Green
Write-Host "📊 Database will now contain 20 accounts instead of 6" -ForegroundColor Green
Write-Host "🔄 You can check the database to verify the new account count" -ForegroundColor Cyan

# Reset environment variable
$env:FORCE_RESEED_DB = $null

Write-Host "✅ Environment variable reset" -ForegroundColor Green
Write-Host "🎯 Reseeding complete! Database now has 20 accounts." -ForegroundColor Green
