# Simple test for the dashboard endpoint using existing users

$baseUrl = "http://localhost:5000"

Write-Host "Testing Dashboard DateTime Fix (Simple)" -ForegroundColor Green
Write-Host "=======================================" -ForegroundColor Green

# Login with existing buyer user
$loginData = @{
    email = "buyer@epicmarketplace.com"
    password = "SecurePassword123!"
} | ConvertTo-Json

Write-Host "1. Logging in with existing buyer..." -ForegroundColor Yellow

try {
    $loginResponse = Invoke-RestMethod -Uri "$baseUrl/api/auth/login" -Method POST -Body $loginData -ContentType "application/json"
    $token = $loginResponse.accessToken
    Write-Host "   ✅ Login successful" -ForegroundColor Green
} catch {
    Write-Host "   ❌ Login failed: $($_.Exception.Message)" -ForegroundColor Red
    
    # Try to get more details
    if ($_.Exception.Response) {
        $reader = New-Object System.IO.StreamReader($_.Exception.Response.GetResponseStream())
        $responseBody = $reader.ReadToEnd()
        Write-Host "   Response: $responseBody" -ForegroundColor Red
    }
    exit 1
}

# Test the buyer dashboard endpoint
Write-Host "2. Testing buyer dashboard endpoint..." -ForegroundColor Yellow

$headers = @{
    "Authorization" = "Bearer $token"
    "Content-Type" = "application/json"
}

try {
    $dashboardResponse = Invoke-RestMethod -Uri "$baseUrl/api/dashboard/buyer" -Method GET -Headers $headers
    Write-Host "   ✅ SUCCESS: Dashboard endpoint works!" -ForegroundColor Green
    Write-Host "   User: $($dashboardResponse.user.email)" -ForegroundColor Cyan
    Write-Host "   Total Purchases: $($dashboardResponse.totalPurchases)" -ForegroundColor Cyan
    Write-Host "   Total Spent: $($dashboardResponse.totalSpent)" -ForegroundColor Cyan
    Write-Host "   Stats - This Month Earnings: $($dashboardResponse.stats.thisMonthEarnings)" -ForegroundColor Cyan
    Write-Host "   Stats - Last Month Earnings: $($dashboardResponse.stats.lastMonthEarnings)" -ForegroundColor Cyan
} catch {
    Write-Host "   ❌ FAILED: Dashboard endpoint still has issues" -ForegroundColor Red
    Write-Host "   Error: $($_.Exception.Message)" -ForegroundColor Red
    
    # Try to get more details from the response
    if ($_.Exception.Response) {
        $reader = New-Object System.IO.StreamReader($_.Exception.Response.GetResponseStream())
        $responseBody = $reader.ReadToEnd()
        Write-Host "   Response Body: $responseBody" -ForegroundColor Red
    }
}

Write-Host "`nTest completed!" -ForegroundColor Green