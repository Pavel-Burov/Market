# Test script to verify the DateTime timezone fix for the dashboard endpoint

$baseUrl = "http://localhost:5000"

Write-Host "Testing Dashboard DateTime Fix" -ForegroundColor Green
Write-Host "================================" -ForegroundColor Green

# First, let's register a test user
$registerData = @{
    email = "testuser@gmail.com"
    password = "TestPassword123!"
    confirmPassword = "TestPassword123!"
} | ConvertTo-Json

Write-Host "1. Registering test user..." -ForegroundColor Yellow

try {
    $registerResponse = Invoke-RestMethod -Uri "$baseUrl/api/auth/register" -Method POST -Body $registerData -ContentType "application/json"
    Write-Host "   Registration successful: $($registerResponse.message)" -ForegroundColor Green
} catch {
    if ($_.Exception.Response.StatusCode -eq 409) {
        Write-Host "   User already exists, continuing..." -ForegroundColor Yellow
    } else {
        Write-Host "   Registration failed: $($_.Exception.Message)" -ForegroundColor Red
    }
}

# Login to get JWT token
$loginData = @{
    email = "testuser@gmail.com"
    password = "TestPassword123!"
} | ConvertTo-Json

Write-Host "2. Logging in..." -ForegroundColor Yellow

try {
    $loginResponse = Invoke-RestMethod -Uri "$baseUrl/api/auth/login" -Method POST -Body $loginData -ContentType "application/json"
    $token = $loginResponse.accessToken
    Write-Host "   Login successful, got JWT token" -ForegroundColor Green
} catch {
    Write-Host "   Login failed: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}

# Test the buyer dashboard endpoint that was failing
Write-Host "3. Testing buyer dashboard endpoint..." -ForegroundColor Yellow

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