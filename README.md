# Epic Games Marketplace API

Полнофункциональная платформа для торговли аккаунтами Epic Games с поддержкой Fortnite и других игр Epic Games Store.

## 🚀 Возможности

- **Публичный каталог аккаунтов**: Просмотр и поиск аккаунтов без авторизации
- **Управление аккаунтами**: Создание, просмотр и управление листингами аккаунтов
- **Мощный поиск**: Текстовый поиск по названию, описанию, тегам и косметическим предметам
- **Фильтрация**: По категориям (Fortnite/EpicGames), ценовому диапазону
- **Детальная информация**: Полные данные об аккаунтах с игровой статистикой
- **Система аутентификации**: JWT токены, регистрация, вход, восстановление пароля
- **Кошелек и транзакции**: Пополнение баланса, покупки, история транзакций
- **Комиссионная система**: Автоматический расчет комиссий с продаж
- **Административная панель**: Управление пользователями, модерация контента
- **API документация**: Полная Swagger/OpenAPI документация
- **Производительность**: Кэширование Redis, оптимизированные запросы к БД

### 🔄 API v1.1 - Оптимизация структуры данных

**Ключевые улучшения:**
- **Унифицированные ответы**: Все API возвращают консистентную структуру `{success, data, message, timestamp, version}`
- **Устранение дублирования**: Убраны повторяющиеся поля цен, счетчиков предметов и валют
- **Улучшенная структура аккаунтов**: Объединены данные Fortnite и Epic Games в единую модель
- **Расширенные метаданные**: Подробная информация о поиске, пагинации и производительности
- **Поддержка валют**: Автоматическая конвертация цен с актуальными курсами валют
- **Детализированная информация о продавцах**: Рейтинги, статистика продаж, верификация
- **Структурированные медиа**: Организованные данные скриншотов и видео с метаданными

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

#### Автоматическая настройка базы данных:

Используйте скрипт для автоматического создания базы данных:

```powershell
# Быстрое создание базы данных (рекомендуется)
.\create-database-simple.ps1 -RunMigrations -SeedData

# Или используйте полный скрипт
.\create-database.ps1 -AdminPassword "your_postgres_password" -RunMigrations -SeedData
```

#### Ручная настройка базы данных:

Если предпочитаете настроить вручную:

```sql
CREATE DATABASE EpicGamesMarketplace;
CREATE USER marketplace_user WITH PASSWORD 'your_secure_password';
GRANT ALL PRIVILEGES ON DATABASE EpicGamesMarketplace TO marketplace_user;
```

#### Настройка конфигурации:

Конфигурация приложения находится в файле `src/EpicGamesMarketplace.API/appsettings.json`.

**Важно**: Все настройки подключения к базе данных автоматически берутся из `appsettings.json`. Убедитесь, что файл содержит правильные параметры:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=EpicGamesMarketplace;Username=postgres;Password=your_secure_password",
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

**Примечание**: Скрипты автоматически читают конфигурацию из `appsettings.json`, поэтому нет необходимости в отдельном файле для разработки.

### 3. Установка зависимостей

```bash
dotnet restore
```

### 4. Быстрый запуск

Используйте скрипт для автоматической настройки и запуска:

```powershell
# Полная настройка и запуск
.\start-application.ps1 -SetupDatabase -SeedData

# Только запуск (если база уже настроена)
.\start-application.ps1
```

### 5. Ручное применение миграций (опционально)

Если не используете скрипты:

```bash
dotnet ef database update --project src/EpicGamesMarketplace.Infrastructure --startup-project src/EpicGamesMarketplace.API
```

### 6. Ручной запуск приложения (опционально)

```bash
dotnet run --project src/EpicGamesMarketplace.API
```

Приложение будет доступно по адресу:
- HTTPS: https://localhost:7001
- HTTP: http://localhost:5001
- Swagger UI: https://localhost:7001/swagger

## � ️ Скрипты автоматизации

Проект включает PowerShell скрипты для упрощения разработки:

### create-database-simple.ps1 (Рекомендуется)
Упрощенный скрипт, автоматически использует пароль из appsettings.json:

```powershell
# Создать базу данных (автоматически найдет пароль)
.\create-database-simple.ps1

# Создать базу данных и применить миграции
.\create-database-simple.ps1 -RunMigrations

# Полная настройка с тестовыми данными
.\create-database-simple.ps1 -RunMigrations -SeedData
```

### create-database.ps1 (Расширенный)
Полный скрипт с дополнительными опциями:

```powershell
# Автоматическое определение способа подключения
.\create-database.ps1

# С конкретным паролем администратора
.\create-database.ps1 -AdminPassword "your_postgres_password"

# Использовать конкретного пользователя администратора
.\create-database.ps1 -AdminUser "postgres" -AdminPassword "your_password"

# Использовать текущего пользователя Windows (trust authentication)
.\create-database.ps1 -UseCurrentUser
```

### start-application.ps1
Запускает приложение с автоматической настройкой:

```powershell
# Быстрый запуск
.\start-application.ps1

# Запуск с настройкой базы данных
.\start-application.ps1 -SetupDatabase

# Полная настройка и запуск
.\start-application.ps1 -SetupDatabase -SeedData

# Production запуск
.\start-application.ps1 -Production -Environment "Production"
```

### run-performance-tests.ps1
Запускает тесты производительности:

```powershell
# Запуск всех тестов производительности
.\run-performance-tests.ps1

# Подробный отчет
.\run-performance-tests.ps1 -ComprehensiveReport

# Пропустить сборку
.\run-performance-tests.ps1 -SkipBuild
```

**Важно**: Все скрипты автоматически читают конфигурацию из `src\EpicGamesMarketplace.API\appsettings.json`

## 🔧 Конфигурация

### Настройка для Production

Для production окружения обновите значения в `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=your-production-db-host;Port=5432;Database=EpicGamesMarketplace;Username=your_db_user;Password=your_secure_db_password",
    "Redis": "your-redis-connection-string"
  },
  "JwtSettings": {
    "SecretKey": "your-production-jwt-secret-key-make-it-very-long-and-secure-at-least-32-characters",
    "Issuer": "EpicGamesMarketplace",
    "Audience": "EpicGamesMarketplace.Users",
    "ExpiryMinutes": 60,
    "AccessTokenExpirationMinutes": 15,
    "RefreshTokenExpirationDays": 7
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
  },
  "CommissionSettings": {
    "DefaultRate": 0.05,
    "MinimumAmount": 1.00
  },
  "FileUploadSettings": {
    "MaxFileSizeMB": 10,
    "AllowedExtensions": [".jpg", ".jpeg", ".png", ".gif"]
  },
  "RateLimitSettings": {
    "RequestsPerMinute": 60,
    "BurstSize": 10
  }
}
```

**Важно для Production**:
- Используйте сильные пароли для базы данных
- JWT SecretKey должен быть минимум 32 символа
- Настройте правильные SMTP параметры для отправки email
- Отключите подробное логирование в production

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

#### Получение каталога аккаунтов (Публичный эндпоинт)
```http
GET /api/accounts/catalog?category=Fortnite&page=1&pageSize=20&minPrice=50&maxPrice=500&sortBy=Price&sortOrder=asc
```

**Особенности:**
- **Не требует авторизации** - публичный доступ к каталогу
- Показывает все доступные аккаунты с **пагинацией и фильтрацией**
- Поддерживает **сортировку** и **ценовые фильтры**

**Параметры запроса:**
- `category` *(необязательно)*: Фильтр по категории (`Fortnite`, `EpicGames`)
- `page` *(необязательно)*: Номер страницы (по умолчанию 1)
- `pageSize` *(необязательно)*: Размер страницы (по умолчанию 20, максимум 100)  
- `minPrice`/`maxPrice` *(необязательно)*: Ценовой диапазон
- `sortBy` *(необязательно)*: Сортировка (`CreatedAt`, `Price`, `Title`)
- `sortOrder` *(необязательно)*: Порядок (`asc`, `desc`)

**Ответ:**
```json
{
  "items": [
    {
      "id": "550e8400-e29b-41d4-a716-446655440000",
      "title": "Epic Fortnite Account - Skull Trooper & Black Knight", 
      "description": "Premium Fortnite account featuring legendary skins...",
      "price": 299.99,
      "category": "Fortnite",
      "status": "Active",
      "isNegotiable": true,
      "isFeatured": true,
      "sellerId": "550e8400-e29b-41d4-a716-446655440001",
      "sellerName": "seller@epicmarketplace.com",
      "fortniteData": {
        "fortniteValue": 250.00,
        "totalItems": 87,
        "outfitCount": 23,
        "items": [...]
      },
      "tags": ["Rare Skins", "Battle Pass"],
      "createdAt": "2024-01-01T10:00:00Z"
    }
  ],
  "totalCount": 5,
  "page": 1,
  "pageSize": 20,
  "totalPages": 1,
  "hasNextPage": false,
  "hasPreviousPage": false
}
```

#### Поиск аккаунтов (Публичный эндпоинт)
```http
GET /api/accounts/search?query=skull%20trooper&category=Fortnite&minPrice=100&maxPrice=500&page=1&pageSize=20&sortBy=Price&sortOrder=asc
```

**Особенности:**
- **Не требует авторизации** - публичный доступ к поиску
- Выполняет текстовый поиск по названию, описанию, тегам
- Для Fortnite аккаунтов: поиск в косметических предметах
- Поддерживает **все фильтры каталога** + текстовый поиск

**Параметры запроса:**
- `query` *(обязательно)*: Поисковая строка для текстового поиска
- `category` *(необязательно)*: Фильтр по категории (`Fortnite`, `EpicGames`)
- `minPrice`/`maxPrice` *(необязательно)*: Ценовой диапазон
- `page` *(необязательно)*: Номер страницы с пагинацией
- `pageSize` *(необязательно)*: Размер страницы (максимум 100)
- `sortBy`/`sortOrder` *(необязательно)*: Сортировка результатов

#### Получение деталей аккаунта (Публичный эндпоинт)
```http
GET /api/accounts/{accountId}
```

**Особенности:**
- **Не требует авторизации** - публичный доступ к деталям
- Возвращает полную информацию об аккаунте
- Включает игровые данные, скриншоты, информацию о продавце

#### Получение рекомендуемых аккаунтов (Публичный эндпоинт)
```http
GET /api/accounts/featured
```

**Особенности:**
- **Не требует авторизации** - публичный доступ к рекомендуемым
- Показывает только избранные аккаунты (IsFeatured = true)
- Отобраны администратором за качество и ценность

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

#### Покупка аккаунта (Новый эндпоинт)
```http
POST /api/accounts/{accountId}/purchase
Authorization: Bearer your-jwt-token
Content-Type: application/json

{
  "paymentMethod": "wallet"
}
```

**Особенности:**
- **Требует авторизацию** - только аутентифицированные пользователи
- **Автоматическая обработка платежа** с баланса кошелька
- **Мгновенная передача данных** аккаунта после успешной покупки
- **Комиссия 5%** удерживается с продавца
- **Защита от покупки собственных** аккаунтов

**Логика покупки:**
1. Проверка доступности аккаунта и баланса покупателя
2. Списание средств с баланса покупателя
3. Зачисление продавцу (с учетом комиссии)
4. Смена статуса аккаунта на "Sold"
5. Передача данных доступа покупателю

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

## 👥 Тестовые данные

При первом запуске или с параметром `-SeedData` создаются:

### Тестовые пользователи
- **Администратор**: `admin@epicmarketplace.com` / `Admin123!`
- **Продавец**: `seller@epicmarketplace.com` / `Seller123!`
- **Покупатель**: `buyer@epicmarketplace.com` / `Buyer123!` (баланс: 100₽)
- **Инфлюенсер**: `influencer@epicmarketplace.com` / `Influencer123!` (комиссия: 5%)

### Примеры игровых аккаунтов
Автоматически создается **5 образцовых аккаунтов**:

1. **Epic Fortnite Account - Skull Trooper & Black Knight** ($299.99)
   - Fortnite аккаунт с легендарными скинами
   - 87 косметических предметов, включая Skull Trooper и Black Knight
   - Рекомендуемый аккаунт

2. **Rare Epic Games Collection - 15+ Games** ($189.99)  
   - Коллекция из 15+ игр Epic Games Store
   - Включает Rocket League, Control, Metro Exodus
   - Рекомендуемый аккаунт

3. **High-Level Fortnite Account - Season 1 Player** ($449.99)
   - Оригинальный аккаунт с 1 сезона
   - 156 косметических предметов, включая Renegade Raider
   - Эксклюзивные предметы первого сезона

4. **Fortnite Starter Pack - Good Stats** ($89.99)
   - Стартовый аккаунт для новичков  
   - 34 косметических предмета
   - Хорошая статистика

5. **Epic Games Bundle - AAA Titles Collection** ($249.99)
   - Премиум коллекция AAA игр
   - GTA V, Assassin's Creed Valhalla, Borderlands 3
   - Рекомендуемый аккаунт

**Подробная информация**: См. файл [SEED_USERS.md](SEED_USERS.md)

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

### Конфигурация и пароли
- **Никогда не храните пароли в коде или скриптах**
- Все настройки подключения читаются из `appsettings.json`
- Используйте переменные окружения для production
- JWT SecretKey должен быть минимум 32 символа
- Регулярно меняйте пароли базы данных

### Аутентификация и авторизация
- JWT токены с refresh token механизмом
- Роли пользователей (buyer, seller, admin)
- API ключи для внешних интеграций
- Автоматическое истечение токенов

### Валидация данных
- Строгая валидация всех входящих данных
- Защита от SQL инъекций через Entity Framework
- XSS защита через кодирование выходных данных
- Валидация файлов при загрузке

### Rate Limiting
- Ограничение количества запросов на пользователя
- Защита от DDoS атак
- Настраиваемые лимиты для разных эндпоинтов
- Автоматическая блокировка при превышении лимитов

## 🐛 Устранение неполадок

### Частые проблемы

#### 1. Ошибка подключения к базе данных
```
Npgsql.PostgresException: 28P01: пользователь "postgres" не прошёл проверку подлинности
```

**Решение:**
- Проверьте настройки в `appsettings.json` файле по пути `src\EpicGamesMarketplace.API\appsettings.json`
- Убедитесь, что PostgreSQL запущен
- Используйте скрипт с правильным паролем: `.\create-database.ps1 -AdminPassword "your_postgres_password"`
- Или попробуйте: `.\create-database.ps1 -UseCurrentUser` для trust authentication
- Проверьте настройки в файле `pg_hba.conf` PostgreSQL

#### 2. JWT токен недействителен
```
401 Unauthorized: The token is invalid
```

**Решение:**
- Проверьте настройку `JwtSettings.SecretKey` в `appsettings.json` (должен быть минимум 32 символа)
- Убедитесь, что токен не истек
- Проверьте формат заголовка Authorization: `Bearer <token>`

#### 3. Redis недоступен
```
StackExchange.Redis.RedisConnectionException: No connection is available
```

**Решение:**
- Установите и запустите Redis
- Проверьте `RedisSettings.ConnectionString` в `appsettings.json`
- Или отключите Redis установив `RedisSettings.Enabled: false`
- Redis не является обязательным для работы приложения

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