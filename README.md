# 🎮 Epic Games Marketplace

Современная платформа для торговли аккаунтами Epic Games и Fortnite с расширенным функционалом поиска, фильтрации и безопасных транзакций.

## 🚀 Особенности

### 📊 Управление аккаунтами
- **Fortnite аккаунты** с детализированной информацией о скинах и предметах
- **Epic Games аккаунты** с библиотеками игр
- **Автоматическая категоризация** на основе стоимости Fortnite vs Epic Games контента
- **Верификация аккаунтов** и проверка безопасности

### 🎨 Fortnite интеграция
- **120+ реальных предметов** из Fortnite API
- **Все типы косметики**: outfits, backpacks, pickaxes, gliders, wraps, emotes
- **Система редкости** с автоматическим ценообразованием
- **Иконки и описания** из официального API

### 🔍 Расширенный поиск
- **Полнотекстовый поиск** с ранжированием релевантности
- **Фильтрация** по категориям, цене, тегам, статусу
- **Faceted navigation** для удобного browsing
- **Кэширование результатов** для быстрого отклика

### 💰 Система ценообразования  
- **Динамическое ценообразование** на основе редкости предметов
- **Конвертация валют** (USD, RUB, EUR)
- **Поддержка торга** и переговоров
- **История цен** и аналитика рынка

### 🛡️ Безопасность
- **JWT аутентификация** с refresh tokens
- **Role-based авторизация** (Admin, Seller, Buyer, Moderator)  
- **Защита от CSRF** и XSS атак
- **Rate limiting** для защиты от злоупотреблений
- **Аудит логирование** всех операций

## 🏗️ Архитектура

### Backend (.NET 8)
```
src/
├── EpicGamesMarketplace.API/          # REST API контроллеры
├── EpicGamesMarketplace.Application/  # Бизнес-логика и CQRS
├── EpicGamesMarketplace.Domain/       # Доменные модели и интерфейсы  
├── EpicGamesMarketplace.Infrastructure/ # База данных, внешние сервисы
└── EpicGamesMarketplace.Tests/        # Unit и интеграционные тесты
```

### Технологии
- **ASP.NET Core 8** с Minimal APIs
- **Entity Framework Core** с PostgreSQL
- **MediatR** для CQRS паттерна
- **AutoMapper** для маппинга объектов
- **Serilog** для структурированного логирования
- **Redis** для кэширования (опционально)
- **Swagger/OpenAPI** для документации API

## 🚦 Быстрый старт

### Предварительные требования
- .NET 8.0 SDK
- PostgreSQL 13+
- Node.js 18+ (для скриптов)
- Visual Studio 2022 или JetBrains Rider

### 1. Клонирование репозитория
```bash
git clone https://github.com/yourusername/epic-games-marketplace.git
cd epic-games-marketplace
```

### 2. Настройка базы данных
```bash
# Создайте базу данных PostgreSQL
createdb EpicGamesMarketplace

# Примените миграции
dotnet ef database update --project src/EpicGamesMarketplace.Infrastructure --startup-project src/EpicGamesMarketplace.API
```

### 3. Конфигурация

Создайте `appsettings.Development.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=EpicGamesMarketplace;Username=postgres;Password=your_password"
  },
  "JwtSettings": {
    "SecretKey": "your-256-bit-secret-key-here",
    "Issuer": "EpicGamesMarketplace",
    "Audience": "EpicGamesMarketplace-Users"
  }
}
```

### 4. Запуск приложения
```bash
# Из корневой директории проекта
dotnet run --project src/EpicGamesMarketplace.API

# Или используйте PowerShell скрипт
./start-application.ps1
```

### 5. Принудительное пересоздание тестовых данных
```bash
# Если нужно обновить тестовые данные
$env:FORCE_RESEED_DB = "true"
dotnet run --project src/EpicGamesMarketplace.API
```

## 🌐 API Endpoints

После запуска приложение будет доступно по адресам:
- **HTTP**: http://localhost:5001
- **HTTPS**: https://localhost:7001  
- **Swagger UI**: https://localhost:7001/swagger

### Основные эндпоинты:

```http
# Каталог аккаунтов
GET /api/accounts/catalog

# Поиск аккаунтов
GET /api/accounts/search?query=skull+trooper

# Фильтрация по категории  
GET /api/accounts/category/fortnite

# Детали аккаунта
GET /api/accounts/{id}

# Аутентификация
POST /api/auth/login
POST /api/auth/register
```

## 📊 Тестовые данные

Система автоматически создает богатый набор тестовых данных:

### 👥 Пользователи
- **admin@epicmarketplace.com** (Admin) - полные права  
- **seller@epicmarketplace.com** (Seller) - продажа аккаунтов
- **buyer@epicmarketplace.com** (Buyer) - покупка аккаунтов
- **moderator@epicmarketplace.com** (Moderator) - модерация контента

### 🎮 Аккаунты  
- **15 объявлений** (12 Fortnite + 3 Epic Games)
- **Ценовой диапазон**: $22 - $204
- **120+ предметов Fortnite** всех типов
- **Реальные данные** из Fortnite API

### 🏷️ Теги
- Rare Skins, OG Account, Battle Pass, Full Access, Verified

## 🧪 Тестирование API

Используйте встроенный Node.js скрипт для тестирования:

```bash
# Из директории scripts/
node test-api.js
```

Пример ответа API:
```json
{
  "items": [
    {
      "id": "guid",
      "title": "Fortnite Premium Account",
      "price": 156.78,
      "category": "Fortnite",
      "total_items": 8,
      "outfit_count": 4,
      "backpack_count": 2,
      "items": [
        {
          "name": "Solid Snake",
          "rarity": "gaminglegends",
          "type": "outfit",
          "value": 25.00
        }
      ]
    }
  ]
}
```

## 🔧 Разработка

### Создание миграции
```bash
dotnet ef migrations add YourMigrationName --project src/EpicGamesMarketplace.Infrastructure --startup-project src/EpicGamesMarketplace.API
```

### Откат миграции  
```bash
dotnet ef database update PreviousMigrationName --project src/EpicGamesMarketplace.Infrastructure --startup-project src/EpicGamesMarketplace.API
```

### Обновление тестовых данных Fortnite
```bash
# Получение новых данных из Fortnite API
cd scripts/
node fetch-all-fortnite-items.js

# Генерация обновленного DatabaseSeeder
node generate-full-seeder.js  
```

## 📁 Структура проекта

```
Epic Games Marketplace/
├── src/                           # Исходный код приложения
│   ├── EpicGamesMarketplace.API/         # API слой
│   ├── EpicGamesMarketplace.Application/ # Бизнес логика  
│   ├── EpicGamesMarketplace.Domain/      # Доменные модели
│   ├── EpicGamesMarketplace.Infrastructure/ # Инфраструктура
│   └── EpicGamesMarketplace.Tests/       # Тесты
├── docs/                          # Документация
│   ├── API_REQUESTS.md           # Примеры API запросов
│   ├── DATABASE_MIGRATION_GUIDE.md # Руководство по миграциям  
│   └── requests/                 # Примеры ответов API
├── scripts/                      # Утилиты и скрипты
│   ├── fetch-all-fortnite-items.js # Получение данных Fortnite API
│   ├── generate-full-seeder.js   # Генерация DatabaseSeeder
│   └── test-api.js              # Тестирование API
└── start-application.ps1        # PowerShell скрипт запуска
```

## 🔑 Ключевые компоненты

### DatabaseSeeder
Автоматически заполняет базу данных:
- **Пользователи и роли**
- **Объявления аккаунтов** с реалистичными ценами
- **FortniteItems** из официального API  
- **Связи и теги**

### CachedAccountListingRepository  
Кэширующий слой с:
- **IgnoreCycles** для предотвращения циклических ссылок JSON
- **Время кэширования**: 5-15 минут в зависимости от типа запроса
- **Автоматическая инвалидация** при обновлениях

### AccountService
Центральный сервис с:
- **Полнотекстовым поиском** с ранжированием  
- **Фильтрацией** по множественным критериям
- **Пагинацией** результатов  
- **Маппингом** в DTO модели

## 📈 Производительность

- **~200ms** - среднее время ответа API
- **5-15 минут** - время кэширования поисковых запросов  
- **PostgreSQL** с индексами на ключевых полях
- **Split queries** для оптимизации JOIN операций
- **AsNoTracking()** для read-only запросов

## 📄 Документация

- **[API Requests](docs/API_REQUESTS.md)** - Примеры всех API запросов
- **[Database Migration Guide](docs/DATABASE_MIGRATION_GUIDE.md)** - Руководство по миграциям
- **[Migration Guide](docs/API_MIGRATION_GUIDE.md)** - Руководство по миграции API
- **Swagger UI** - https://localhost:7001/swagger (при запуске)

## 🤝 Вклад в проект

1. Fork проекта
2. Создайте feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit изменения (`git commit -m 'Add some AmazingFeature'`)
4. Push в branch (`git push origin feature/AmazingFeature`)  
5. Откройте Pull Request

## 📝 Лицензия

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