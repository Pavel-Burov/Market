# Epic Games Marketplace - Руководство по установке

Подробное руководство по установке и настройке Epic Games Marketplace API.

## 📋 Системные требования

### Обязательные компоненты

- **.NET 9.0 SDK** или выше
- **PostgreSQL 13+** (база данных)
- **Windows 10/11** или **Linux** или **macOS**

### Рекомендуемые компоненты

- **Redis 6+** (для кэширования)
- **Visual Studio 2022** или **VS Code** (для разработки)
- **PostgreSQL клиент (psql)** (для управления БД)
- **Git** (для клонирования репозитория)

## 🚀 Быстрая установка

### 1. Клонирование репозитория

```bash
git clone <repository-url>
cd EpicGamesMarketplace
```

### 2. Настройка конфигурации

Настройте файлы конфигурации в `src/EpicGamesMarketplace.API/`:

**Основные настройки в appsettings.json:**

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=EpicGamesMarketplace;Username=postgres;Password=your_actual_password",
    "Redis": "localhost:6379"
  },
  "JwtSettings": {
    "SecretKey": "your-super-secret-jwt-key-here-make-it-long-and-secure-at-least-32-characters",
    "Issuer": "EpicGamesMarketplace",
    "Audience": "EpicGamesMarketplace.Users",
    "ExpiryMinutes": 60
  }
}
```

### 3. Установка PostgreSQL

#### Windows:
1. Скачайте PostgreSQL с [официального сайта](https://www.postgresql.org/download/windows/)
2. Установите PostgreSQL с настройками по умолчанию
3. Запомните пароль для пользователя `postgres`

#### Linux (Ubuntu/Debian):
```bash
sudo apt update
sudo apt install postgresql postgresql-contrib
sudo systemctl start postgresql
sudo systemctl enable postgresql

# Настройка пароля для postgres
sudo -u postgres psql
\password postgres
\q
```

#### macOS:
```bash
# Используя Homebrew
brew install postgresql
brew services start postgresql

# Настройка пароля
psql postgres
\password postgres
\q
```

### 4. Создание базы данных

Используйте наш скрипт для автоматической настройки:

```powershell
# Windows PowerShell
./test-database-connection.ps1 -CreateDatabase -RunMigrations

# Или вручную через psql
psql -U postgres -h localhost
CREATE DATABASE EpicGamesMarketplace;
\q
```

### 5. Запуск приложения

```powershell
# Полная настройка и запуск
./start-application.ps1 -SetupDatabase

# Или просто запуск (если БД уже настроена)
./start-application.ps1
```

## 🔧 Подробная настройка

### Настройка базы данных PostgreSQL

#### 1. Проверка подключения

```powershell
./test-database-connection.ps1
```

#### 2. Создание базы данных и пользователя

```sql
-- Подключение к PostgreSQL как суперпользователь
psql -U postgres -h localhost

-- Создание базы данных
CREATE DATABASE EpicGamesMarketplace;

-- Создание пользователя (опционально)
CREATE USER marketplace_user WITH PASSWORD 'secure_password';
GRANT ALL PRIVILEGES ON DATABASE EpicGamesMarketplace TO marketplace_user;

-- Выход
\q
```

#### 3. Применение миграций

```bash
dotnet ef database update --project src/EpicGamesMarketplace.Infrastructure --startup-project src/EpicGamesMarketplace.API
```

### Настройка Redis (опционально)

#### Windows:
1. Скачайте Redis для Windows с [GitHub](https://github.com/microsoftarchive/redis/releases)
2. Установите и запустите Redis
3. По умолчанию Redis работает на `localhost:6379`

#### Linux:
```bash
sudo apt install redis-server
sudo systemctl start redis-server
sudo systemctl enable redis-server
```

#### macOS:
```bash
brew install redis
brew services start redis
```

#### Проверка Redis:
```bash
redis-cli ping
# Должен вернуть: PONG
```

### Настройка переменных окружения

#### Полный пример appsettings.json файла:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=EpicGamesMarketplace;Username=postgres;Password=your_secure_password",
    "Redis": "localhost:6379"
  },
  "JwtSettings": {
    "SecretKey": "your-super-secret-jwt-key-here-make-it-long-and-secure-at-least-32-characters",
    "Issuer": "EpicGamesMarketplace",
    "Audience": "EpicGamesMarketplace.Users",
    "ExpiryMinutes": 60,
    "AccessTokenExpirationMinutes": 15,
    "RefreshTokenExpirationDays": 7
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
  },
  "FileUploadSettings": {
    "MaxFileSizeMB": 10,
    "AllowedExtensions": [".jpg", ".jpeg", ".png", ".gif"]
  },
  "RateLimitSettings": {
    "RequestsPerMinute": 60,
    "BurstSize": 10
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "Urls": "https://localhost:7001;http://localhost:5001"
}
```

#### Настройка email (для восстановления пароля):

Для Gmail:
1. Включите двухфакторную аутентификацию
2. Создайте пароль приложения в настройках Google Account
3. Используйте этот пароль в `SMTP_PASSWORD`

## 🧪 Тестирование установки

### 1. Проверка подключения к базе данных

```powershell
./test-database-connection.ps1
```

### 2. Запуск тестов

```bash
# Все тесты
dotnet test

# Только unit тесты
dotnet test tests/EpicGamesMarketplace.UnitTests

# Тесты производительности
./run-performance-tests.ps1
```

### 3. Проверка API

После запуска приложения:

- **Swagger UI**: https://localhost:7001/swagger
- **Health Check**: https://localhost:7001/health
- **API Base**: https://localhost:7001/api

### 4. Тестирование с cURL

```bash
# Health check
curl -k https://localhost:7001/health

# Регистрация пользователя
curl -X POST https://localhost:7001/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "test@example.com",
    "password": "TestPassword123!",
    "confirmPassword": "TestPassword123!"
  }' \
  -k
```

## 🐳 Docker установка

### 1. Создание Docker образа

```bash
docker build -t epic-games-marketplace .
```

### 2. Запуск с Docker Compose

```bash
docker-compose up -d
```

### 3. Docker Compose файл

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
      POSTGRES_USER: postgres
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

## 🔧 Устранение неполадок

### Частые проблемы

#### 1. Ошибка подключения к PostgreSQL

**Проблема:**
```
Npgsql.PostgresException: 28P01: пользователь "postgres" не прошёл проверку подлинности
```

**Решение:**
1. Проверьте пароль в `appsettings.json` файле
2. Убедитесь, что PostgreSQL запущен
3. Проверьте настройки `pg_hba.conf`

#### 2. Порт уже используется

**Проблема:**
```
Unable to bind to https://localhost:7001
```

**Решение:**
1. Измените порты в `appsettings.json` файле (секция "Urls")
2. Или остановите процесс, использующий порт:
```bash
# Windows
netstat -ano | findstr :7001
taskkill /PID <PID> /F

# Linux/macOS
lsof -ti:7001 | xargs kill -9
```

#### 3. Ошибки миграций

**Проблема:**
```
Unable to create migration
```

**Решение:**
```bash
# Сброс миграций
dotnet ef database drop --project src/EpicGamesMarketplace.Infrastructure --startup-project src/EpicGamesMarketplace.API

# Повторное применение
dotnet ef database update --project src/EpicGamesMarketplace.Infrastructure --startup-project src/EpicGamesMarketplace.API
```

#### 4. Redis недоступен

**Проблема:**
```
StackExchange.Redis.RedisConnectionException
```

**Решение:**
1. Установите и запустите Redis
2. Или отключите Redis в `appsettings.json`:
```json
{
  "RedisSettings": {
    "Enabled": false
  }
}
```

### Логи и диагностика

#### Просмотр логов приложения

Логи сохраняются в:
- Консоль (Development)
- Файлы в `logs/` (Production)

#### Включение подробного логирования

В `appsettings.Development.json`:
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Debug",
      "Microsoft.EntityFrameworkCore.Database.Command": "Information"
    }
  }
}
```

## 📊 Мониторинг производительности

### Настройка мониторинга

1. **Application Insights** (Azure):
```json
{
  "ApplicationInsights": {
    "ConnectionString": "your-connection-string"
  }
}
```

2. **Prometheus + Grafana**:
```bash
# Добавить метрики эндпоинт
app.MapMetrics();
```

### Тесты производительности

```bash
# Запуск тестов производительности
./run-performance-tests.ps1

# С подробным отчетом
./run-performance-tests.ps1 -ComprehensiveReport
```

## 🚀 Production развертывание

### Подготовка к production

1. **Обновите переменные окружения**:
```env
ASPNETCORE_ENVIRONMENT=Production
DB_PASSWORD=secure_production_password
JWT_SECRET=very-long-and-secure-production-jwt-secret
```

2. **Настройте HTTPS сертификаты**
3. **Настройте reverse proxy (nginx/IIS)**
4. **Настройте мониторинг и логирование**
5. **Настройте резервное копирование БД**

### Проверка готовности к production

```bash
# Проверка конфигурации
dotnet run --project src/EpicGamesMarketplace.API --environment Production --dry-run

# Тесты безопасности
dotnet test tests/EpicGamesMarketplace.SecurityTests

# Нагрузочные тесты
./run-performance-tests.ps1 -Production
```

## 📞 Поддержка

При возникновении проблем:

1. Проверьте [FAQ](FAQ.md)
2. Просмотрите [Issues](https://github.com/your-repo/issues)
3. Запустите диагностику: `./test-database-connection.ps1`
4. Проверьте логи приложения

## 📚 Дополнительные ресурсы

- [API Documentation](API_REQUESTS.md)
- [cURL Examples](CURL_EXAMPLES.md)
- [Performance Testing](../tests/EpicGamesMarketplace.IntegrationTests/Performance/README.md)
- [Architecture Overview](ARCHITECTURE.md)