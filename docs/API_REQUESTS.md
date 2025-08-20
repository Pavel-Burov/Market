# Epic Games Marketplace - Примеры API запросов

Этот документ содержит примеры HTTP запросов для всех основных эндпоинтов API.

## 📋 Список всех доступных эндпоинтов

### Accounts
- `GET /api/Accounts/catalog` - Получение каталога аккаунтов
- `GET /api/Accounts/{id}` - Получение деталей аккаунта по ID
- `GET /api/Accounts/search` - Поиск аккаунтов
- `GET /api/Accounts/featured` - Получение рекомендуемых аккаунтов
- `POST /api/Accounts` - Создание листинга аккаунта
- `POST /api/Accounts/add_account` - Создание листинга аккаунта (legacy endpoint)
- `GET /api/Accounts/my-listings` - Получение листингов продавца
- `PATCH /api/Accounts/{id}/status` - Обновление статуса листинга

### Auth
- `POST /api/Auth/register` - Регистрация пользователя
- `POST /api/Auth/login` - Вход в систему
- `POST /api/Auth/refresh` - Обновление токена
- `POST /api/Auth/logout` - Выход из системы
- `POST /api/Auth/forgot-password` - Запрос восстановления пароля
- `POST /api/Auth/reset-password` - Сброс пароля
- `POST /api/Auth/verify-email` - Подтверждение email
- `POST /api/Auth/resend-verification` - Повторная отправка подтверждения email

### Dashboard
- `GET /api/Dashboard/seller` - Дашборд продавца
- `GET /api/Dashboard/buyer` - Дашборд покупателя
- `GET /api/Dashboard/admin` - Дашборд администратора
- `GET /api/Dashboard` - Дашборд в зависимости от роли пользователя

### Health
- `GET /api/Health` - Проверка состояния системы

### User
- `GET /api/User/profile` - Получение профиля пользователя
- `PUT /api/User/profile` - Обновление профиля пользователя
- `GET /api/User/me` - Получение информации о текущем пользователе
- `POST /api/User/change-password` - Смена пароля
- `GET /api/User/balance` - Получение баланса пользователя
- `PATCH /api/User/{userId}/role` - Обновление роли пользователя (только админ)
- `GET /api/User/{userId}` - Получение пользователя по ID (только админ)

### Wallet
- `GET /api/Wallet/balance` - Получение баланса кошелька
- `POST /api/Wallet/deposit` - Пополнение баланса
- `GET /api/Wallet/transactions` - История транзакций
- `GET /api/Wallet/transactions/{transactionId}` - Детали транзакции
- `GET /api/Wallet/check-balance` - Проверка достаточности баланса

## 🔐 Аутентификация

### Регистрация нового пользователя

```http
POST https://localhost:7001/api/auth/register
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "SecurePassword123!",
  "confirmPassword": "SecurePassword123!"
}
```

**Ответ (201 Created):**
```json
{
  "message": "Пользователь зарегистрирован успешно",
  "userId": "550e8400-e29b-41d4-a716-446655440000"
}
```

### Вход в систему

```http
POST https://localhost:7001/api/auth/login
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "SecurePassword123!"
}
```

**Ответ (200 OK):**
```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "refreshToken": "550e8400-e29b-41d4-a716-446655440000",
  "expiresAt": "2024-01-01T12:15:00Z",
  "user": {
    "id": "550e8400-e29b-41d4-a716-446655440000",
    "email": "user@example.com",
    "role": "buyer"
  }
}
```

### Обновление токена

```http
POST https://localhost:7001/api/auth/refresh
Content-Type: application/json

{
  "refreshToken": "550e8400-e29b-41d4-a716-446655440000"
}
```

### Восстановление пароля

```http
POST https://localhost:7001/api/auth/forgot-password
Content-Type: application/json

{
  "email": "user@example.com"
}
```

### Сброс пароля

```http
POST https://localhost:7001/api/auth/reset-password
Content-Type: application/json

{
  "token": "reset-token-here",
  "newPassword": "NewSecurePassword123!",
  "confirmPassword": "NewSecurePassword123!"
}
```

## 👤 Управление пользователем

### Получение профиля пользователя

```http
GET https://localhost:7001/api/user/profile
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

**Ответ (200 OK):**
```json
{
  "id": "550e8400-e29b-41d4-a716-446655440000",
  "email": "user@example.com",
  "firstName": "John",
  "lastName": "Doe",
  "phoneNumber": "+1234567890",
  "role": "buyer",
  "isEmailVerified": true,
  "createdAt": "2024-01-01T10:00:00Z",
  "lastLoginAt": "2024-01-01T12:00:00Z"
}
```

### Обновление профиля

```http
PUT https://localhost:7001/api/user/profile
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
Content-Type: application/json

{
  "firstName": "John",
  "lastName": "Doe",
  "phoneNumber": "+1234567890"
}
```

### Смена пароля

```http
POST https://localhost:7001/api/user/change-password
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
Content-Type: application/json

{
  "currentPassword": "OldPassword123!",
  "newPassword": "NewPassword123!",
  "confirmNewPassword": "NewPassword123!"
}
```

### Подтверждение email

```http
POST https://localhost:7001/api/user/verify-email
Content-Type: application/json

{
  "token": "email-verification-token"
}
```

## 🎮 Управление аккаунтами

### 🔍 Разница между каталогом и поиском аккаунтов

**Каталог аккаунтов** (`/api/accounts/catalog`):
- Показывает **все доступные** аккаунты без текстового поиска
- Подходит для **просмотра полного ассортимента** 
- Можно фильтровать только по **категории** (Fortnite/EpicGames)
- Результаты отсортированы по **актуальности и популярности**
- Используется для **главной страницы каталога**

**Поиск аккаунтов** (`/api/accounts/search`):
- Выполняет **текстовый поиск** по названию, описанию, тегам
- Требует обязательную **поисковую строку** (query)
- Дополнительные фильтры: **категория, ценовой диапазон**
- Ищет в косметических предметах для Fortnite аккаунтов
- Используется для **поиска конкретных аккаунтов**

---

### Получение каталога аккаунтов

```http
GET https://localhost:7001/api/accounts/catalog?category=Fortnite&page=1&pageSize=20&minPrice=50&maxPrice=500&sortBy=Price&sortOrder=asc
```

**Описание:** Возвращает каталог всех доступных аккаунтов с пагинацией и фильтрацией. Публичный эндпоинт, не требует авторизации.

**Параметры запроса:**
- `category` *(необязательно)*: Фильтр по категории аккаунтов
  - `Fortnite` - только аккаунты Fortnite с косметикой и статистикой
  - `EpicGames` - только аккаунты Epic Games Store с коллекцией игр  
  - *Без параметра* - все категории аккаунтов

- `page` *(необязательно)*: Номер страницы (по умолчанию 1)
  - Минимум: 1
  - Пример: `page=1`

- `pageSize` *(необязательно)*: Количество элементов на странице (по умолчанию 20, максимум 100)  
  - Диапазон: 1-100
  - Пример: `pageSize=20`

- `minPrice` *(необязательно)*: Минимальная цена в USD
  - Показывает только аккаунты **дороже** указанной суммы
  - Пример: `minPrice=50.00`

- `maxPrice` *(необязательно)*: Максимальная цена в USD
  - Показывает только аккаунты **дешевле** указанной суммы  
  - Пример: `maxPrice=500.00`

- `sortBy` *(необязательно)*: Поле для сортировки (по умолчанию `CreatedAt`)
  - `CreatedAt` - по дате создания
  - `Price` - по цене
  - `Title` - по названию
  - Пример: `sortBy=Price`

- `sortOrder` *(необязательно)*: Порядок сортировки (по умолчанию `desc`)
  - `asc` - по возрастанию
  - `desc` - по убыванию
  - Пример: `sortOrder=asc`

**Ответ (200 OK):**
```json
{
  "items": [
    {
      "id": "550e8400-e29b-41d4-a716-446655440000",
      "title": "Epic Fortnite Account - Skull Trooper & Black Knight",
      "description": "Premium Fortnite account featuring the legendary Skull Trooper and Black Knight outfits...",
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
        "backpackCount": 15,
        "pickaxeCount": 12,
        "gliderCount": 8,
        "wrapCount": 6,
        "emoteCount": 23,
        "typeCounts": {
          "outfit": 23,
          "backpack": 15,
          "pickaxe": 12,
          "glider": 8,
          "wrap": 6,
          "emote": 23
        },
        "items": [
          {
            "itemId": "cid_028_athena_commando_f",
            "name": "Skull Trooper",
            "rarity": "legendary",
            "type": "outfit",
            "iconUrl": "https://fortnite-api.com/images/cosmetics/br/cid_028_athena_commando_f/icon.png",
            "description": "The ultimate Halloween outfit",
            "value": 15.00
          }
        ]
      },
      "epicData": null,
      "screenshots": [],
      "tags": ["Rare Skins", "Battle Pass", "Full Access"],
      "createdAt": "2024-01-01T10:00:00Z",
      "updatedAt": "2024-01-01T11:00:00Z"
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

### Поиск аккаунтов

```http
GET https://localhost:7001/api/accounts/search?query=skull%20trooper&category=Fortnite&minPrice=100&maxPrice=500&page=1&pageSize=20&sortBy=Price&sortOrder=asc
```

**Описание:** Выполняет текстовый поиск по аккаунтам с фильтрами и пагинацией. Публичный эндпоинт, не требует авторизации.

**Параметры запроса:**
- `query` *(обязательно)*: Поисковая строка для текстового поиска
  - Ищет совпадения в **названии**, **описании**, **тегах** аккаунтов
  - Для Fortnite: также ищет в **названиях косметических предметов**
  - Примеры: `"Skull Trooper"`, `"Battle Pass"`, `"rare skins"`, `"Rocket League"`
  
- `category` *(необязательно)*: Фильтр по категории для сужения результатов
  - `Fortnite` - поиск только среди Fortnite аккаунтов
  - `EpicGames` - поиск только среди аккаунтов Epic Games Store
  - *Без параметра* - поиск по всем категориям
  
- `minPrice` *(необязательно)*: Минимальная цена в USD
  - Показывает только аккаунты **дороже** указанной суммы
  - Примеры: `50.00`, `100.00`, `250.00`
  
- `maxPrice` *(необязательно)*: Максимальная цена в USD  
  - Показывает только аккаунты **дешевле** указанной суммы
  - Примеры: `200.00`, `500.00`, `1000.00`

- `page` *(необязательно)*: Номер страницы (по умолчанию 1)
- `pageSize` *(необязательно)*: Количество элементов на странице (по умолчанию 20, максимум 100)
- `sortBy` *(необязательно)*: Поле для сортировки (`CreatedAt`, `Price`, `Title`)
- `sortOrder` *(необязательно)*: Порядок сортировки (`asc`, `desc`)

### Получение деталей аккаунта

```http
GET https://localhost:7001/api/accounts/550e8400-e29b-41d4-a716-446655440000
```

**Описание:** Возвращает подробную информацию об аккаунте по его уникальному идентификатору. Публичный эндпоинт, не требует авторизации.

**Параметры пути:**
- `id` *(обязательно)*: Уникальный идентификатор аккаунта в формате GUID
  - Пример: `550e8400-e29b-41d4-a716-446655440000`

**Возвращает:**
- Полную информацию об аккаунте, включая игровые данные
- Информацию о продавце (без личных данных)  
- Скриншоты и изображения
- Теги и категории
- Для Fortnite: список косметических предметов, статистика
- Для Epic Games: список игр в коллекции

### Создание листинга аккаунта

```http
POST https://localhost:7001/api/accounts
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
Content-Type: application/json

{
  "title": "Epic Fortnite Account with Rare Skins",
  "description": "High-level Fortnite account with exclusive skins, high V-Bucks balance, and impressive stats",
  "price": 200.00,
  "category": "Fortnite",
  "fortniteAccountData": {
    "vBucks": 5000,
    "level": 120,
    "battlePassTier": 100,
    "rareSkins": ["Black Knight", "Skull Trooper", "Renegade Raider"],
    "wins": 250,
    "kills": 1500,
    "kd": 2.1,
    "winRate": 15.5
  },
  "epicAccountData": {
    "games": ["Fortnite", "Rocket League", "Fall Guys"],
    "epicGamesTitles": ["Fortnite", "Rocket League", "Fall Guys", "Unreal Tournament"]
  },
  "tags": ["rare-skins", "high-level", "battle-pass"]
}
```

**Ответ (201 Created):**
```json
{
  "id": "550e8400-e29b-41d4-a716-446655440000",
  "message": "Листинг аккаунта создан успешно",
  "status": "pending_review"
}
```

### Обновление листинга аккаунта

```http
PUT https://localhost:7001/api/accounts/550e8400-e29b-41d4-a716-446655440000
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
Content-Type: application/json

{
  "title": "Updated Title",
  "description": "Updated description",
  "price": 180.00
}
```

### Удаление листинга аккаунта

```http
DELETE https://localhost:7001/api/accounts/550e8400-e29b-41d4-a716-446655440000
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

### Покупка аккаунта

```http
POST https://localhost:7001/api/accounts/550e8400-e29b-41d4-a716-446655440000/purchase
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
Content-Type: application/json

{
  "paymentMethod": "wallet"
}
```

**Описание:** Покупка аккаунта с автоматическим списанием средств с баланса покупателя и зачислением продавцу (с учетом комиссии). Требует авторизации.

**Параметры тела запроса:**
- `paymentMethod` *(обязательно)*: Способ оплаты
  - `wallet` - с баланса кошелька (единственный доступный метод)
  - `card` - банковской картой (пока не реализовано)

- `paymentDetails` *(необязательно)*: Дополнительные данные для оплаты (зарезервировано)

**Логика покупки:**
1. Проверка доступности аккаунта (статус `Active`)
2. Проверка что покупатель ≠ продавец  
3. Проверка достаточности средств на балансе
4. Списание с баланса покупателя
5. Зачисление продавцу (с учетом комиссии 5%)
6. Смена статуса аккаунта на `Sold`
7. Передача данных доступа к аккаунту

**Ответ (200 OK):**
```json
{
  "success": true,
  "purchaseId": "550e8400-e29b-41d4-a716-446655440002",
  "message": "Purchase completed successfully",
  "accountDetails": {
    "username": "epic_account_12345",
    "email": "account1@example.com",
    "password": "SecurePassword123!",
    "emailPassword": "EmailPass456!"
  },
  "transactionId": "550e8400-e29b-41d4-a716-446655440003"
}
```

**Ошибки покупки:**
```json
{
  "success": false,
  "error": "Insufficient balance. Required: $299.99, Available: $100.00"
}
```

```json
{
  "success": false,  
  "error": "Account is not available for purchase"
}
```

```json
{
  "success": false,
  "error": "You cannot purchase your own account"
}
```

### Получение рекомендуемых аккаунтов

```http
GET https://localhost:7001/api/accounts/featured?category=Fortnite&page=1&pageSize=20&minPrice=100&sortBy=Price&sortOrder=asc
```

**Описание:** Возвращает список избранных аккаунтов с фильтрацией и пагинацией. Публичный эндпоинт, не требует авторизации.

**Параметры запроса:**
- `category` *(необязательно)*: Фильтр по категории (`Fortnite`, `EpicGames`)
- `page` *(необязательно)*: Номер страницы (по умолчанию 1)  
- `pageSize` *(необязательно)*: Количество элементов (по умолчанию 20, максимум 100)
- `minPrice` *(необязательно)*: Минимальная цена в USD
- `maxPrice` *(необязательно)*: Максимальная цена в USD
- `sortBy` *(необязательно)*: Поле сортировки (`CreatedAt`, `Price`, `Title`)
- `sortOrder` *(необязательно)*: Порядок сортировки (`asc`, `desc`)

**Особенности:**
- Показывает только аккаунты с флагом `IsFeatured = true`
- Аккаунты отобраны за **высокое качество** и **особую ценность**
- Подходят для **демонстрации возможностей** платформы  
- Идеально для **главной страницы** и **рекламных материалов**

## 💰 Управление кошельком

### Получение баланса

```http
GET https://localhost:7001/api/wallet/balance
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

**Ответ (200 OK):**
```json
{
  "balance": 500.00,
  "currency": "USD",
  "lastUpdated": "2024-01-01T12:00:00Z"
}
```

### Пополнение баланса

```http
POST https://localhost:7001/api/wallet/deposit
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
Content-Type: application/json

{
  "amount": 100.00,
  "paymentMethod": "credit_card",
  "paymentDetails": {
    "cardNumber": "4111111111111111",
    "expiryMonth": "12",
    "expiryYear": "2025",
    "cvv": "123",
    "cardholderName": "John Doe"
  }
}
```

**Ответ (200 OK):**
```json
{
  "transactionId": "550e8400-e29b-41d4-a716-446655440003",
  "message": "Баланс пополнен успешно",
  "newBalance": 600.00,
  "amount": 100.00
}
```

### История транзакций

```http
GET https://localhost:7001/api/wallet/transactions?page=1&pageSize=20&type=all&startDate=2024-01-01&endDate=2024-01-31
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

**Параметры запроса:**
- `page` (optional): Номер страницы
- `pageSize` (optional): Размер страницы
- `type` (optional): `all`, `deposit`, `purchase`, `sale`, `withdrawal`
- `startDate` (optional): Дата начала (YYYY-MM-DD)
- `endDate` (optional): Дата окончания (YYYY-MM-DD)

**Ответ (200 OK):**
```json
{
  "transactions": [
    {
      "id": "550e8400-e29b-41d4-a716-446655440003",
      "type": "deposit",
      "amount": 100.00,
      "description": "Пополнение баланса",
      "status": "completed",
      "createdAt": "2024-01-01T12:00:00Z",
      "completedAt": "2024-01-01T12:01:00Z"
    },
    {
      "id": "550e8400-e29b-41d4-a716-446655440004",
      "type": "purchase",
      "amount": -150.00,
      "description": "Покупка аккаунта: Fortnite Account with Rare Skins",
      "status": "completed",
      "accountId": "550e8400-e29b-41d4-a716-446655440000",
      "createdAt": "2024-01-01T11:00:00Z",
      "completedAt": "2024-01-01T11:01:00Z"
    }
  ],
  "pagination": {
    "currentPage": 1,
    "pageSize": 20,
    "totalItems": 25,
    "totalPages": 2
  }
}
```

### Вывод средств

```http
POST https://localhost:7001/api/wallet/withdraw
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
Content-Type: application/json

{
  "amount": 50.00,
  "withdrawalMethod": "bank_transfer",
  "bankDetails": {
    "accountNumber": "1234567890",
    "routingNumber": "123456789",
    "accountHolderName": "John Doe"
  }
}
```

## 📊 Дашборд и статистика

### Получение дашборда пользователя

```http
GET https://localhost:7001/api/dashboard
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

**Ответ (200 OK):**
```json
{
  "user": {
    "totalPurchases": 5,
    "totalSales": 3,
    "totalSpent": 750.00,
    "totalEarned": 450.00,
    "currentBalance": 200.00
  },
  "recentActivity": [
    {
      "type": "purchase",
      "description": "Купил аккаунт Fortnite",
      "amount": -150.00,
      "date": "2024-01-01T12:00:00Z"
    }
  ],
  "activeListings": 2,
  "pendingPurchases": 0,
  "notifications": [
    {
      "id": "550e8400-e29b-41d4-a716-446655440005",
      "type": "info",
      "message": "Ваш аккаунт был продан!",
      "isRead": false,
      "createdAt": "2024-01-01T10:00:00Z"
    }
  ]
}
```

### Статистика продаж (для продавцов)

```http
GET https://localhost:7001/api/dashboard/sales-stats?period=month
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

**Параметры запроса:**
- `period`: `week`, `month`, `quarter`, `year`

## 🔍 Поиск и фильтрация

### Расширенный поиск

```http
POST https://localhost:7001/api/accounts/advanced-search
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
Content-Type: application/json

{
  "query": "fortnite",
  "category": "Fortnite",
  "priceRange": {
    "min": 50,
    "max": 300
  },
  "fortniteFilters": {
    "minLevel": 50,
    "minVBucks": 1000,
    "requiredSkins": ["Skull Trooper"],
    "minWins": 100
  },
  "sortBy": "price",
  "sortOrder": "asc",
  "page": 1,
  "pageSize": 20
}
```

### Получение фильтров

```http
GET https://localhost:7001/api/accounts/filters
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

**Ответ (200 OK):**
```json
{
  "categories": ["Fortnite", "EpicGames"],
  "priceRanges": [
    {"label": "До $50", "min": 0, "max": 50},
    {"label": "$50-$100", "min": 50, "max": 100},
    {"label": "$100-$200", "min": 100, "max": 200},
    {"label": "Свыше $200", "min": 200, "max": null}
  ],
  "fortniteFilters": {
    "levelRanges": [
      {"label": "1-50", "min": 1, "max": 50},
      {"label": "51-100", "min": 51, "max": 100},
      {"label": "100+", "min": 100, "max": null}
    ],
    "popularSkins": ["Skull Trooper", "Renegade Raider", "Black Knight"],
    "vBucksRanges": [
      {"label": "До 1000", "min": 0, "max": 1000},
      {"label": "1000-5000", "min": 1000, "max": 5000},
      {"label": "5000+", "min": 5000, "max": null}
    ]
  }
}
```

## 🛡️ Администрирование (только для админов)

### Получение всех пользователей

```http
GET https://localhost:7001/api/admin/users?page=1&pageSize=50&role=all&status=all
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
X-API-Key: your-admin-api-key
```

### Модерация листингов

```http
POST https://localhost:7001/api/admin/accounts/550e8400-e29b-41d4-a716-446655440000/moderate
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
X-API-Key: your-admin-api-key
Content-Type: application/json

{
  "action": "approve",
  "reason": "Листинг соответствует требованиям"
}
```

### Блокировка пользователя

```http
POST https://localhost:7001/api/admin/users/550e8400-e29b-41d4-a716-446655440001/block
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
X-API-Key: your-admin-api-key
Content-Type: application/json

{
  "reason": "Нарушение правил платформы",
  "duration": "permanent"
}
```

## 📈 Аналитика и отчеты

### Получение аналитики платформы

```http
GET https://localhost:7001/api/analytics/platform?period=month
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
X-API-Key: your-admin-api-key
```

### Экспорт данных

```http
GET https://localhost:7001/api/export/transactions?format=csv&startDate=2024-01-01&endDate=2024-01-31
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

## 🔔 Уведомления

### Получение уведомлений

```http
GET https://localhost:7001/api/notifications?page=1&pageSize=20&unreadOnly=false
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

### Отметить уведомление как прочитанное

```http
PUT https://localhost:7001/api/notifications/550e8400-e29b-41d4-a716-446655440005/read
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

## 🏥 Мониторинг системы

### Health Check

```http
GET https://localhost:7001/health
```

**Ответ (200 OK):**
```json
{
  "status": "Healthy",
  "checks": {
    "database": "Healthy",
    "redis": "Healthy",
    "email": "Healthy"
  },
  "duration": "00:00:00.0234567",
  "timestamp": "2024-01-01T12:00:00Z"
}
```

### Метрики системы

```http
GET https://localhost:7001/metrics
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
X-API-Key: your-admin-api-key
```

## 🚨 Обработка ошибок

### Стандартный формат ошибок

```json
{
  "error": {
    "code": "VALIDATION_ERROR",
    "message": "Данные запроса содержат ошибки",
    "details": [
      {
        "field": "email",
        "message": "Email адрес обязателен"
      },
      {
        "field": "password",
        "message": "Пароль должен содержать минимум 8 символов"
      }
    ],
    "timestamp": "2024-01-01T12:00:00Z",
    "traceId": "550e8400-e29b-41d4-a716-446655440000"
  }
}
```

### Коды ошибок

- `400 Bad Request` - Неверный запрос
- `401 Unauthorized` - Не авторизован
- `403 Forbidden` - Доступ запрещен
- `404 Not Found` - Ресурс не найден
- `409 Conflict` - Конфликт данных
- `422 Unprocessable Entity` - Ошибка валидации
- `429 Too Many Requests` - Превышен лимит запросов
- `500 Internal Server Error` - Внутренняя ошибка сервера

## 📝 Примечания

### Заголовки запросов

Все запросы должны содержать:
```
Content-Type: application/json
Authorization: Bearer {your-jwt-token}
```

Для админских запросов дополнительно:
```
X-API-Key: {your-api-key}
```

### Пагинация

Все эндпоинты с пагинацией возвращают:
```json
{
  "items": [...],
  "pagination": {
    "currentPage": 1,
    "pageSize": 20,
    "totalItems": 100,
    "totalPages": 5,
    "hasNextPage": true,
    "hasPreviousPage": false
  }
}
```

### Rate Limiting

- Обычные пользователи: 60 запросов в минуту
- Админы: 120 запросов в минуту
- При превышении лимита возвращается `429 Too Many Requests`

### Версионирование API

Текущая версия API: `v1`
Все эндпоинты начинаются с `/api/`
#
## Создание листинга аккаунта (новый формат)

```http
POST https://localhost:7001/api/accounts
X-API-Key: your-api-key-here
Content-Type: application/json

{
  "seller_id": "550e8400-e29b-41d4-a716-446655440000",
  "title": "Epic Fortnite Account with Rare Skins",
  "description": "High-level Fortnite account with exclusive skins including Skull Trooper and Black Knight. Account has over 2500 V-Bucks and impressive battle royale statistics. Perfect for collectors and competitive players.",
  "account_id": "epic_account_12345",
  "email": "account@example.com",
  "password": "SecureAccountPassword123!",
  "email_password": "EmailPassword456!",
  "price": 1500.0,
  "category_id": 9,
  "fortnite_value": 1200.0,
  "outfit_count": 23,
  "outfits": [
    {
      "id": "cid_028_athena_commando_f",
      "name": "Skull Trooper",
      "rarity": "legendary",
      "type": "outfit",
      "icon_url": "https://fortnite-api.com/images/cosmetics/br/cid_028_athena_commando_f/icon.png"
    },
    {
      "id": "cid_017_athena_commando_m",
      "name": "Black Knight",
      "rarity": "legendary", 
      "type": "outfit",
      "icon_url": "https://fortnite-api.com/images/cosmetics/br/cid_017_athena_commando_m/icon.png"
    }
  ],
  "backpack_count": 15,
  "pickaxe_count": 10,
  "glider_count": 8,
  "wrap_count": 5,
  "emote_count": 20,
  "total_items": 100,
  "type_counts": {
    "outfit": 23,
    "backpack": 15,
    "pickaxe": 10,
    "glider": 8,
    "wrap": 5,
    "emote": 20
  },
  "epic_games_value": 300.0,
  "total_games": 5,
  "games": [
    "Fortnite",
    "Rocket League", 
    "Fall Guys"
  ],
  "epic_games_titles": [
    "Fortnite Battle Royale",
    "Rocket League",
    "Fall Guys: Ultimate Knockout"
  ],
  "total_cost_rub": 150000.0,
  "total_cost_usd": 1500.0,
  "formatted_total_rub": "150,000 RUB",
  "formatted_total_usd": "$1,500.00",
  "screenshots": [
    "https://example.com/screenshots/account_overview.jpg",
    "https://example.com/screenshots/rare_skins.jpg"
  ],
  "tags": [
    "rare-skins",
    "high-level",
    "battle-pass",
    "skull-trooper"
  ],
  "is_negotiable": false,
  "is_featured": false
}
```

**Ответ (200 OK):**
```json
{
  "success": true,
  "id": "550e8400-e29b-41d4-a716-446655440001",
  "message": "Account listing created successfully",
  "status": "pending_review"
}
```