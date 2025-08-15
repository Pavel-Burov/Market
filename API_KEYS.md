# API Keys для Epic Games Marketplace

## Созданные API ключи:

### 1. Admin API Key
- **User**: admin@epicmarketplace.com
- **Role**: Admin
- **API Key**: `egm_ZfCp1Nq85q7hYAbkGtJYMSvVw3j8RL8t`
- **Created**: 7/21/2025 8:20:25 PM
- **Status**: Active

### 2. Seller API Key
- **User**: seller@epicmarketplace.com
- **Role**: Seller
- **API Key**: `egm_Nnpf9f8ok3ALtae3eSzbk22opemUwVhT`
- **Created**: 7/21/2025 8:20:57 PM
- **Status**: Active

## Как использовать API ключи:

### 1. В заголовках HTTP запросов:
```
X-API-Key: egm_ZfCp1Nq85q7hYAbkGtJYMSvVw3j8RL8t
```

### 2. Пример curl запроса:
```bash
curl -X POST http://localhost:5000/api/accounts \
  -H "X-API-Key: egm_Nnpf9f8ok3ALtae3eSzbk22opemUwVhT" \
  -H "Content-Type: application/json" \
  -d '@add_account_to_marketplace_request.json'
```

### 3. Пример PowerShell запроса:
```powershell
$headers = @{
    "X-API-Key" = "egm_Nnpf9f8ok3ALtae3eSzbk22opemUwVhT"
    "Content-Type" = "application/json"
}

Invoke-RestMethod -Uri "http://localhost:5000/api/accounts" -Method POST -Headers $headers -Body (Get-Content "add_account_to_marketplace_request.json" -Raw)
```

## Конфигурация:

Приложение использует следующие источники конфигурации:
1. **appsettings.json** - основные настройки для production
2. **appsettings.Development.json** - настройки для разработки (переопределяют основные)

### Текущие настройки подключения к БД:
- **Host**: localhost
- **Port**: 5432
- **Database**: EpicGamesMarketplace
- **Username**: postgres
- **Password**: *берется из appsettings.json*

**Важно**: Все настройки подключения автоматически читаются из файла:
`e:\dubai\production\Market\src\EpicGamesMarketplace.API\appsettings.json`

### JWT настройки (Development):
- **SecretKey**: DevelopmentSecretKeyThatIsAtLeast32CharactersLong!
- **Issuer**: EpicGamesMarketplace.Dev
- **Audience**: EpicGamesMarketplace.Dev.Users
- **AccessTokenExpirationMinutes**: 60
- **RefreshTokenExpirationDays**: 30

## Создание новых API ключей:

Для создания новых API ключей используйте утилиту:
```bash
cd ApiKeyGenerator
dotnet run
```

Выберите пользователя из списка и получите новый API ключ.