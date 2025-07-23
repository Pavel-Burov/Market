# Epic Games Marketplace API

Полнофункциональная платформа для торговли аккаунтами Epic Games с поддержкой Fortnite и других игр Epic Games Store.

## 🚀 Возможности

- **Управление аккаунтами**: Создание, просмотр и управление листингами аккаунтов
- **Поиск и фильтрация**: Мощная система поиска по категориям, играм и характеристикам
- **Система аутентификации**: JWT токены, регистрация, вход, восстановление пароля
- **Кошелек и транзакции**: Пополнение баланса, покупки, история транзакций
- **Комиссионная система**: Автоматический расчет комиссий с продаж
- **Административная панель**: Управление пользователями, модерация контента
- **API документация**: Полная Swagger/OpenAPI документация
- **Производительность**: Кэширование Redis, оптимизированные запросы к БД

## 📋 Требования

- .NET 9.0 SDK
- PostgreSQL 13+
- Redis (опционально, для кэширования)
- Visual Studio 2022 или VS Code

## ⚙️ Установка и настройка

### 1. Клонирование репозитория

```bash
git clone <repository-url>
cd EpicGamesMarketplace
```

### 2. Настройка базы данных

#### Создание базы данных PostgreSQL:

```sql
  CREATE DATABASE EpicGamesMarketplace;
CREATE USER marketplace_user WITH PASSWORD 'your_password';
GRANT ALL PRIVILEGES ON DATABASE EpicGamesMarketplace TO marketplace_user;
```

#### Настройка конфигурации:

Конфигурация приложения находится в файлах `appsettings.json` и `appsettings.Development.json` в папке `src/EpicGamesMarketplace.API/`.

Основные настройки в `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=EpicGamesMarketplace;Username=marketplace_user;Password=your_password",
    "Redis": "localhost:6379"
  },
  "JwtSettings": {
    "SecretKey": "your-super-secret-jwt-key-here-make-it-long-and-secure",
    "Issuer": "EpicGamesMarketplace",
    "Audience": "EpicGamesMarketplace.Users",
    "ExpiryMinutes": 60
  },
  "RedisSettings": {
    "ConnectionString": "localhost:6379",
    "Enabled": true
  },
  "EmailSettings": {
    "SmtpHost": "smtp.gmail.com",
    "SmtpPort": 587,
    "Username": "your-email@gmail.com",
    "Password": "your-app-password",
    "FromEmail": "noreply@epicgamesmarketplace.com",
    "EnableSsl": true
  },
  "CommissionSettings": {
    "DefaultRate": 0.05,
    "MinimumAmount": 1.00
  }
}
```

Для разработки используйте `appsettings.Development.json` с отладочными настройками.

### 3. Установка зависимостей

```bash
dotnet restore
```

### 4. Применение миграций

```bash
dotnet ef database update --project src/EpicGamesMarketplace.Infrastructure --startup-project src/EpicGamesMarketplace.API
```

### 5. Запуск приложения

```bash
dotnet run --project src/EpicGamesMarketplace.API
```

Приложение будет доступно по адресу:
- HTTPS: https://localhost:7001
- HTTP: http://localhost:5001
- Swagger UI: https://localhost:7001/swagger

## 🔧 Конфигурация

### Настройка для Production

Для production окружения обновите значения в `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=your-production-db-host;Port=5432;Database=EpicGamesMarketplace;Username=marketplace_user;Password=your-secure-password",
    "Redis": "your-redis-connection-string"
  },
  "JwtSettings": {
    "SecretKey": "your-production-jwt-secret-key-make-it-very-long-and-secure",
    "Issuer": "EpicGamesMarketplace",
    "Audience": "EpicGamesMarketplace.Users",
    "ExpiryMinutes": 60
  },
  "RedisSettings": {
    "ConnectionString": "your-redis-connection-string",
    "Enabled": true
  },
  "EmailSettings": {
    "SmtpHost": "your-smtp-host",
    "SmtpPort": 587,
    "Username": "your-smtp-username",
    "Password": "your-smtp-password",
    "FromEmail": "noreply@yourdomain.com",
    "EnableSsl": true
  }
}
```

## 📚 API Документация

### Аутентификация

#### Регистрация пользователя
```http
POST /api/auth/register
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "SecurePassword123!",
  "confirmPassword": "SecurePassword123!"
}
```

#### Вход в систему
```http
POST /api/auth/login
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "SecurePassword123!"
}
```

**Ответ:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "refreshToken": "refresh-token-here",
  "expiresAt": "2024-01-01T12:00:00Z",
  "user": {
    "id": "user-id",
    "email": "user@example.com",
    "role": "buyer"
  }
}
```

#### Обновление токена
```http
POST /api/auth/refresh
Content-Type: application/json

{
  "refreshToken": "your-refresh-token"
}
```

### Управление аккаунтами

#### Получение каталога аккаунтов
```http
GET /api/accounts/catalog?category=Fortnite&page=1&pageSize=20
Authorization: Bearer your-jwt-token
```

**Параметры запроса:**
- `category` (optional): Fortnite, EpicGames
- `page` (optional): Номер страницы (по умолчанию 1)
- `pageSize` (optional): Размер страницы (по умолчанию 20, максимум 100)
- `minPrice` (optional): Минимальная цена
- `maxPrice` (optional): Максимальная цена

**Ответ:**
```json
{
  "items": [
    {
      "id": "account-id",
      "title": "Fortnite Account with Rare Skins",
      "description": "Account with exclusive skins and V-Bucks",
      "price": 150.00,
      "category": "Fortnite",
      "seller": {
        "id": "seller-id",
        "username": "seller123",
        "rating": 4.8
      },
      "fortniteData": {
        "vBucks": 2500,
        "level": 85,
        "battlePassTier": 100,
        "rareSkins": ["Skull Trooper", "Renegade Raider"]
      },
      "createdAt": "2024-01-01T10:00:00Z"
    }
  ],
  "totalCount": 150,
  "page": 1,
  "pageSize": 20,
  "totalPages": 8
}
```

#### Поиск аккаунтов
```http
GET /api/accounts/search?query=fortnite&page=1&pageSize=20
Authorization: Bearer your-jwt-token
```

#### Создание листинга аккаунта
```http
POST /api/accounts
Authorization: Bearer your-jwt-token
Content-Type: application/json

{
  "title": "Epic Fortnite Account",
  "description": "Account with rare skins and high level",
  "price": 200.00,
  "category": "Fortnite",
  "fortniteAccountData": {
    "vBucks": 5000,
    "level": 120,
    "battlePassTier": 100,
    "rareSkins": ["Black Knight", "Skull Trooper"],
    "wins": 250,
    "kills": 1500
  }
}
```

#### Покупка аккаунта
```http
POST /api/accounts/{accountId}/purchase
Authorization: Bearer your-jwt-token
Content-Type: application/json

{
  "paymentMethod": "wallet"
}
```

### Управление кошельком

#### Получение баланса
```http
GET /api/wallet/balance
Authorization: Bearer your-jwt-token
```

**Ответ:**
```json
{
  "balance": 500.00,
  "currency": "USD"
}
```

#### Пополнение баланса
```http
POST /api/wallet/deposit
Authorization: Bearer your-jwt-token
Content-Type: application/json

{
  "amount": 100.00,
  "paymentMethod": "credit_card"
}
```

#### История транзакций
```http
GET /api/wallet/transactions?page=1&pageSize=20
Authorization: Bearer your-jwt-token
```

### Управление пользователем

#### Получение профиля
```http
GET /api/user/profile
Authorization: Bearer your-jwt-token
```

#### Обновление профиля
```http
PUT /api/user/profile
Authorization: Bearer your-jwt-token
Content-Type: application/json

{
  "firstName": "John",
  "lastName": "Doe",
  "phoneNumber": "+1234567890"
}
```

#### Смена пароля
```http
POST /api/user/change-password
Authorization: Bearer your-jwt-token
Content-Type: application/json

{
  "currentPassword": "OldPassword123!",
  "newPassword": "NewPassword123!",
  "confirmNewPassword": "NewPassword123!"
}
```

## 🧪 Тестирование

### Запуск всех тестов
```bash
dotnet test
```

### Запуск unit тестов
```bash
dotnet test tests/EpicGamesMarketplace.UnitTests
```

### Запуск интеграционных тестов
```bash
dotnet test tests/EpicGamesMarketplace.IntegrationTests
```

### Запуск тестов производительности
```bash
./run-performance-tests.ps1
```

### Тестирование с покрытием кода
```bash
dotnet test --collect:"XPlat Code Coverage"
```

## 🚀 Развертывание

### Docker

Создайте `Dockerfile`:

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["src/EpicGamesMarketplace.API/EpicGamesMarketplace.API.csproj", "src/EpicGamesMarketplace.API/"]
COPY ["src/EpicGamesMarketplace.Application/EpicGamesMarketplace.Application.csproj", "src/EpicGamesMarketplace.Application/"]
COPY ["src/EpicGamesMarketplace.Domain/EpicGamesMarketplace.Domain.csproj", "src/EpicGamesMarketplace.Domain/"]
COPY ["src/EpicGamesMarketplace.Infrastructure/EpicGamesMarketplace.Infrastructure.csproj", "src/EpicGamesMarketplace.Infrastructure/"]
RUN dotnet restore "src/EpicGamesMarketplace.API/EpicGamesMarketplace.API.csproj"
COPY . .
WORKDIR "/src/src/EpicGamesMarketplace.API"
RUN dotnet build "EpicGamesMarketplace.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "EpicGamesMarketplace.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "EpicGamesMarketplace.API.dll"]
```

### docker-compose.yml

```yaml
version: '3.8'

services:
  api:
    build: .
    ports:
      - "5001:80"
      - "7001:443"
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - DB_HOST=postgres
      - DB_PASSWORD=your_password
      - REDIS_CONNECTION_STRING=redis:6379
    depends_on:
      - postgres
      - redis

  postgres:
    image: postgres:13
    environment:
      POSTGRES_DB: EpicGamesMarketplace
      POSTGRES_USER: marketplace_user
      POSTGRES_PASSWORD: your_password
    ports:
      - "5432:5432"
    volumes:
      - postgres_data:/var/lib/postgresql/data

  redis:
    image: redis:7-alpine
    ports:
      - "6379:6379"

volumes:
  postgres_data:
```

### Запуск с Docker Compose
```bash
docker-compose up -d
```

## 📊 Мониторинг и логирование

### Структурированное логирование

Приложение использует Serilog для структурированного логирования:

```json
{
  "timestamp": "2024-01-01T10:00:00.000Z",
  "level": "Information",
  "messageTemplate": "User {UserId} purchased account {AccountId}",
  "properties": {
    "UserId": "user-123",
    "AccountId": "account-456",
    "Amount": 150.00
  }
}
```

### Health Checks

Доступны по адресу `/health`:

```http
GET /health
```

**Ответ:**
```json
{
  "status": "Healthy",
  "checks": {
    "database": "Healthy",
    "redis": "Healthy"
  },
  "duration": "00:00:00.0234567"
}
```

## 🔒 Безопасность

### Аутентификация и авторизация
- JWT токены с refresh token механизмом
- Роли пользователей (buyer, seller, admin)
- API ключи для внешних интеграций

### Валидация данных
- Строгая валидация всех входящих данных
- Защита от SQL инъекций через Entity Framework
- XSS защита через кодирование выходных данных

### Rate Limiting
- Ограничение количества запросов на пользователя
- Защита от DDoS атак
- Настраиваемые лимиты для разных эндпоинтов

## 🐛 Устранение неполадок

### Частые проблемы

#### 1. Ошибка подключения к базе данных
```
Npgsql.PostgresException: 28P01: пользователь "postgres" не прошёл проверку подлинности
```

**Решение:**
- Проверьте настройки в `appsettings.json` файле
- Убедитесь, что PostgreSQL запущен
- Проверьте права пользователя базы данных

#### 2. JWT токен недействителен
```
401 Unauthorized: The token is invalid
```

**Решение:**
- Проверьте настройку `JwtSettings.SecretKey` в `appsettings.json`
- Убедитесь, что токен не истек
- Проверьте формат заголовка Authorization

#### 3. Redis недоступен
```
StackExchange.Redis.RedisConnectionException: No connection is available
```

**Решение:**
- Установите и запустите Redis
- Проверьте `RedisSettings.ConnectionString` в `appsettings.json`
- Или отключите Redis установив `RedisSettings.Enabled: false`

### Логи приложения

Логи сохраняются в:
- Консоль (Development)
- Файлы в `logs/` директории (Production)
- Elasticsearch (если настроен)

### Производительность

Для мониторинга производительности:
- Используйте Application Insights (Azure)
- Настройте Prometheus + Grafana
- Запускайте регулярные тесты производительности

## 📞 Поддержка

- **Документация API**: `/swagger`
- **Health Check**: `/health`
- **Метрики**: `/metrics` (если настроен Prometheus)

## 📄 Лицензия

MIT License - см. файл [LICENSE](LICENSE) для деталей.