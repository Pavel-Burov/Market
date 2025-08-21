# Create Account API

## Обзор

Endpoint `POST /api/accounts` позволяет создавать новые объявления аккаунтов на маркетплейсе с использованием плоской структуры данных.

## Endpoint

```http
POST /api/accounts
Content-Type: application/json
X-API-Key: your_api_key
```

## Структура запроса

```json
{
  "seller_id": "seller_uuid",
  "title": "Epic Games Account with 23 Fortnite Skins",
  "description": "Generated English description...",
  
  // Данные аккаунта (плоско)
  "account_id": "epic_account_id",
  "email": "new_email@example.com", 
  "password": "account_password",
  "email_password": "email_password",
  
  // Данные листинга (плоско)
  "price": 1500.0,
  "category_id": 9,
  
  // Данные Fortnite (плоско)
  "fortnite_value": 1200.0,
  "outfit_count": 23,
  "outfits": [
    {
      "id": "cid_123",
      "name": "Skin Name",
      "rarity": "legendary", 
      "type": "outfit",
      "icon_url": "https://fortnite-api.com/images/..."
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
    "pickaxe": 10
  },
  
  // Данные Epic Games (плоско)
  "epic_games_value": 300.0,
  "total_games": 5,
  "games": ["Game Title 1", "Game Title 2"],
  "total_cost_rub": 15000.0,
  "total_cost_usd": 150.0,
  "formatted_total_rub": "15,000 RUB",
  "formatted_total_usd": "$150.00",
  
  // Опциональные поля (плоско)
  "screenshots": [],
  "tags": [],
  "is_negotiable": false,
  "is_featured": false
}
```

## Структура ответа

### Успешный ответ (200 OK)

```json
{
  "success": true,
  "message": "Аккаунт успешно добавлен на маркетплейс",
  "listing_id": "listing_12345",
  "listing_url": "https://marketplace.example.com/listings/listing_12345",
  "price": 1500.0,
  "price_usd": 16.67,
  "status": "active"
}
```

### Ошибка валидации (400 Bad Request)

```json
{
  "success": false,
  "error": "Invalid seller ID format",
  "status": "validation_error"
}
```

## Поля запроса

### Обязательные поля

| Поле | Тип | Описание |
|------|-----|----------|
| `seller_id` | string | UUID продавца в формате строки |
| `title` | string | Название объявления |
| `description` | string | Описание аккаунта |
| `account_id` | string | ID аккаунта Epic Games |
| `email` | string | Email аккаунта |
| `password` | string | Пароль аккаунта |
| `price` | decimal | Цена в рублях |
| `category_id` | int | ID категории (9 - Mixed) |

### Данные Fortnite

| Поле | Тип | Описание |
|------|-----|----------|
| `fortnite_value` | decimal | Оценочная стоимость Fortnite контента |
| `outfit_count` | int | Количество скинов |
| `outfits` | array | Список скинов с деталями |
| `backpack_count` | int | Количество рюкзаков |
| `pickaxe_count` | int | Количество кирок |
| `glider_count` | int | Количество планеров |
| `wrap_count` | int | Количество обёрток |
| `emote_count` | int | Количество эмоций |
| `total_items` | int | Общее количество предметов |
| `type_counts` | object | Словарь с количеством по типам |

### Данные Epic Games

| Поле | Тип | Описание |
|------|-----|----------|
| `epic_games_value` | decimal | Оценочная стоимость игр |
| `total_games` | int | Количество игр |
| `games` | array | Список названий игр |
| `total_cost_rub` | decimal | Общая стоимость в рублях |
| `total_cost_usd` | decimal | Общая стоимость в долларах |
| `formatted_total_rub` | string | Отформатированная стоимость в рублях |
| `formatted_total_usd` | string | Отформатированная стоимость в долларах |

### Опциональные поля

| Поле | Тип | Описание |
|------|-----|----------|
| `email_password` | string | Пароль от email |
| `screenshots` | array | Массив URL скриншотов |
| `tags` | array | Массив тегов |
| `is_negotiable` | bool | Торг возможен (по умолчанию false) |
| `is_featured` | bool | Рекомендуемое объявление (по умолчанию false) |

## Поля ответа

| Поле | Тип | Описание |
|------|-----|----------|
| `success` | bool | Статус успеха операции |
| `message` | string | Сообщение о результате |
| `listing_id` | string | ID созданного объявления |
| `listing_url` | string | URL объявления |
| `price` | decimal | Цена в рублях |
| `price_usd` | decimal | Цена в долларах (курс ~90 RUB/USD) |
| `status` | string | Статус объявления ("active") |
| `error` | string | Сообщение об ошибке (при неуспехе) |

## Валидация

- `seller_id` должен быть валидным GUID в формате строки
- Продавец должен существовать и иметь роль Seller или Admin
- `category_id` должен быть валидным значением из enum
- `email` должен иметь валидный формат
- `price` должен быть положительным числом

## Конвертация валют

Система автоматически конвертирует цену из рублей в доллары по курсу 1 USD = 90 RUB.

## Примеры использования

### cURL

```bash
curl -X POST "https://api.marketplace.com/api/accounts" \
  -H "Content-Type: application/json" \
  -H "X-API-Key: your_api_key" \
  -d '{
    "seller_id": "123e4567-e89b-12d3-a456-426614174000",
    "title": "Premium Fortnite Account",
    "description": "Account with rare skins and items",
    "account_id": "epic_account_123",
    "email": "account@example.com",
    "password": "secure_password",
    "price": 1500.0,
    "category_id": 9,
    "fortnite_value": 1200.0,
    "outfit_count": 23,
    "total_items": 100
  }'
```

### Python

```python
import requests

data = {
    "seller_id": "123e4567-e89b-12d3-a456-426614174000",
    "title": "Premium Fortnite Account",
    "description": "Account with rare skins and items",
    "account_id": "epic_account_123",
    "email": "account@example.com",
    "password": "secure_password",
    "price": 1500.0,
    "category_id": 9,
    "fortnite_value": 1200.0,
    "outfit_count": 23,
    "total_items": 100
}

response = requests.post(
    'https://api.marketplace.com/api/accounts',
    headers={
        'Content-Type': 'application/json',
        'X-API-Key': 'your_api_key'
    },
    json=data
)

result = response.json()
print(f"Success: {result['success']}")
if result['success']:
    print(f"Listing ID: {result['listing_id']}")
    print(f"Price USD: ${result['price_usd']}")
```

### JavaScript/Node.js

```javascript
const axios = require('axios');

const data = {
  seller_id: "123e4567-e89b-12d3-a456-426614174000",
  title: "Premium Fortnite Account",
  description: "Account with rare skins and items",
  account_id: "epic_account_123",
  email: "account@example.com",
  password: "secure_password",
  price: 1500.0,
  category_id: 9,
  fortnite_value: 1200.0,
  outfit_count: 23,
  total_items: 100
};

axios.post('https://api.marketplace.com/api/accounts', data, {
  headers: {
    'Content-Type': 'application/json',
    'X-API-Key': 'your_api_key'
  }
})
.then(response => {
  console.log('Success:', response.data.success);
  if (response.data.success) {
    console.log('Listing ID:', response.data.listing_id);
    console.log('Price USD: $', response.data.price_usd);
  }
})
.catch(error => {
  console.error('Error:', error.response.data);
});
```

## Статусы HTTP

- `200 OK` - Успешное создание объявления
- `400 Bad Request` - Ошибка валидации или неверные данные
- `401 Unauthorized` - Неверный или отсутствующий API ключ
- `500 Internal Server Error` - Внутренняя ошибка сервера

## Связанные endpoints

- `GET /api/accounts` - Получить список объявлений
- `GET /api/accounts/{id}` - Получить детали объявления
- `POST /api/accounts/full-data` - Создать объявление с полными данными
- `PATCH /api/accounts/{id}/status` - Обновить статус объявления
