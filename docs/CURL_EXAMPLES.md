# Epic Games Marketplace - Примеры cURL запросов

Этот документ содержит примеры cURL команд для тестирования API.

## 🔐 Аутентификация

### Регистрация нового пользователя

```bash
curl -X POST https://localhost:7001/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "test@example.com",
    "password": "TestPassword123!",
    "confirmPassword": "TestPassword123!"
  }' \
  -k
```

### Вход в систему

```bash
curl -X POST https://localhost:7001/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "test@example.com",
    "password": "TestPassword123!"
  }' \
  -k
```

**Сохранение токена в переменную:**
```bash
TOKEN=$(curl -s -X POST https://localhost:7001/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "test@example.com",
    "password": "TestPassword123!"
  }' \
  -k | jq -r '.accessToken')

echo "Token: $TOKEN"
```

### Обновление токена

```bash
curl -X POST https://localhost:7001/api/auth/refresh \
  -H "Content-Type: application/json" \
  -d '{
    "refreshToken": "your-refresh-token-here"
  }' \
  -k
```

## 👤 Управление пользователем

### Получение профиля

```bash
curl -X GET https://localhost:7001/api/user/profile \
  -H "Authorization: Bearer $TOKEN" \
  -k
```

### Обновление профиля

```bash
curl -X PUT https://localhost:7001/api/user/profile \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "firstName": "John",
    "lastName": "Doe",
    "phoneNumber": "+1234567890"
  }' \
  -k
```

### Смена пароля

```bash
curl -X POST https://localhost:7001/api/user/change-password \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "currentPassword": "TestPassword123!",
    "newPassword": "NewPassword123!",
    "confirmNewPassword": "NewPassword123!"
  }' \
  -k
```

## 🎮 Управление аккаунтами

### Получение каталога аккаунтов

```bash
curl -X GET "https://localhost:7001/api/accounts/catalog?category=Fortnite&page=1&pageSize=20" \
  -H "Authorization: Bearer $TOKEN" \
  -k
```

### Поиск аккаунтов

```bash
curl -X GET "https://localhost:7001/api/accounts/search?query=fortnite&page=1&pageSize=10" \
  -H "Authorization: Bearer $TOKEN" \
  -k
```

### Получение деталей аккаунта

```bash
ACCOUNT_ID="550e8400-e29b-41d4-a716-446655440000"
curl -X GET "https://localhost:7001/api/accounts/$ACCOUNT_ID" \
  -H "Authorization: Bearer $TOKEN" \
  -k
```

### Создание листинга аккаунта

```bash
curl -X POST https://localhost:7001/api/accounts \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Epic Fortnite Account",
    "description": "High-level account with rare skins",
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
  }' \
  -k
```

### Покупка аккаунта

```bash
ACCOUNT_ID="550e8400-e29b-41d4-a716-446655440000"
curl -X POST "https://localhost:7001/api/accounts/$ACCOUNT_ID/purchase" \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "paymentMethod": "wallet"
  }' \
  -k
```

## 💰 Управление кошельком

### Получение баланса

```bash
curl -X GET https://localhost:7001/api/wallet/balance \
  -H "Authorization: Bearer $TOKEN" \
  -k
```

### Пополнение баланса

```bash
curl -X POST https://localhost:7001/api/wallet/deposit \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "amount": 100.00,
    "paymentMethod": "credit_card"
  }' \
  -k
```

### История транзакций

```bash
curl -X GET "https://localhost:7001/api/wallet/transactions?page=1&pageSize=20" \
  -H "Authorization: Bearer $TOKEN" \
  -k
```

## 📊 Дашборд

### Получение дашборда

```bash
curl -X GET https://localhost:7001/api/dashboard \
  -H "Authorization: Bearer $TOKEN" \
  -k
```

## 🔍 Расширенный поиск

### Поиск с фильтрами

```bash
curl -X POST https://localhost:7001/api/accounts/advanced-search \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "query": "fortnite",
    "category": "Fortnite",
    "priceRange": {
      "min": 50,
      "max": 300
    },
    "fortniteFilters": {
      "minLevel": 50,
      "minVBucks": 1000,
      "requiredSkins": ["Skull Trooper"]
    },
    "sortBy": "price",
    "sortOrder": "asc",
    "page": 1,
    "pageSize": 20
  }' \
  -k
```

## 🏥 Мониторинг

### Health Check

```bash
curl -X GET https://localhost:7001/health -k
```

### Проверка статуса с подробностями

```bash
curl -X GET https://localhost:7001/health \
  -H "Accept: application/json" \
  -k | jq '.'
```

## 🛡️ Администрирование

### Получение списка пользователей (админ)

```bash
ADMIN_TOKEN="your-admin-token"
API_KEY="your-admin-api-key"

curl -X GET "https://localhost:7001/api/admin/users?page=1&pageSize=50" \
  -H "Authorization: Bearer $ADMIN_TOKEN" \
  -H "X-API-Key: $API_KEY" \
  -k
```

### Модерация листинга (админ)

```bash
ACCOUNT_ID="550e8400-e29b-41d4-a716-446655440000"
curl -X POST "https://localhost:7001/api/admin/accounts/$ACCOUNT_ID/moderate" \
  -H "Authorization: Bearer $ADMIN_TOKEN" \
  -H "X-API-Key: $API_KEY" \
  -H "Content-Type: application/json" \
  -d '{
    "action": "approve",
    "reason": "Листинг соответствует требованиям"
  }' \
  -k
```

## 📈 Аналитика

### Получение аналитики платформы

```bash
curl -X GET "https://localhost:7001/api/analytics/platform?period=month" \
  -H "Authorization: Bearer $ADMIN_TOKEN" \
  -H "X-API-Key: $API_KEY" \
  -k
```

## 🔔 Уведомления

### Получение уведомлений

```bash
curl -X GET "https://localhost:7001/api/notifications?page=1&pageSize=20" \
  -H "Authorization: Bearer $TOKEN" \
  -k
```

### Отметить уведомление как прочитанное

```bash
NOTIFICATION_ID="550e8400-e29b-41d4-a716-446655440005"
curl -X PUT "https://localhost:7001/api/notifications/$NOTIFICATION_ID/read" \
  -H "Authorization: Bearer $TOKEN" \
  -k
```

## 🧪 Полезные скрипты для тестирования

### Скрипт для полного тестирования API

```bash
#!/bin/bash

# Настройки
BASE_URL="https://localhost:7001"
EMAIL="test@example.com"
PASSWORD="TestPassword123!"

echo "🧪 Тестирование Epic Games Marketplace API"
echo "=========================================="

# 1. Регистрация пользователя
echo "1. Регистрация пользователя..."
curl -s -X POST "$BASE_URL/api/auth/register" \
  -H "Content-Type: application/json" \
  -d "{
    \"email\": \"$EMAIL\",
    \"password\": \"$PASSWORD\",
    \"confirmPassword\": \"$PASSWORD\"
  }" \
  -k > /dev/null

# 2. Вход в систему
echo "2. Вход в систему..."
TOKEN=$(curl -s -X POST "$BASE_URL/api/auth/login" \
  -H "Content-Type: application/json" \
  -d "{
    \"email\": \"$EMAIL\",
    \"password\": \"$PASSWORD\"
  }" \
  -k | jq -r '.accessToken')

if [ "$TOKEN" != "null" ] && [ -n "$TOKEN" ]; then
  echo "✅ Токен получен: ${TOKEN:0:20}..."
else
  echo "❌ Ошибка получения токена"
  exit 1
fi

# 3. Получение профиля
echo "3. Получение профиля пользователя..."
PROFILE=$(curl -s -X GET "$BASE_URL/api/user/profile" \
  -H "Authorization: Bearer $TOKEN" \
  -k)

USER_ID=$(echo $PROFILE | jq -r '.id')
echo "✅ ID пользователя: $USER_ID"

# 4. Получение каталога
echo "4. Получение каталога аккаунтов..."
CATALOG=$(curl -s -X GET "$BASE_URL/api/accounts/catalog?pageSize=5" \
  -H "Authorization: Bearer $TOKEN" \
  -k)

TOTAL_ITEMS=$(echo $CATALOG | jq -r '.pagination.totalItems')
echo "✅ Найдено аккаунтов: $TOTAL_ITEMS"

# 5. Получение баланса
echo "5. Проверка баланса кошелька..."
BALANCE=$(curl -s -X GET "$BASE_URL/api/wallet/balance" \
  -H "Authorization: Bearer $TOKEN" \
  -k)

CURRENT_BALANCE=$(echo $BALANCE | jq -r '.balance')
echo "✅ Текущий баланс: $CURRENT_BALANCE USD"

# 6. Health Check
echo "6. Проверка состояния системы..."
HEALTH=$(curl -s -X GET "$BASE_URL/health" -k)
STATUS=$(echo $HEALTH | jq -r '.status')
echo "✅ Статус системы: $STATUS"

echo ""
echo "🎉 Тестирование завершено успешно!"
```

### Скрипт для нагрузочного тестирования

```bash
#!/bin/bash

# Нагрузочное тестирование каталога
BASE_URL="https://localhost:7001"
CONCURRENT_REQUESTS=10
TOTAL_REQUESTS=100

echo "🚀 Нагрузочное тестирование каталога"
echo "Параллельных запросов: $CONCURRENT_REQUESTS"
echo "Всего запросов: $TOTAL_REQUESTS"

# Получение токена (предполагается, что пользователь уже зарегистрирован)
TOKEN=$(curl -s -X POST "$BASE_URL/api/auth/login" \
  -H "Content-Type: application/json" \
  -d '{
    "email": "test@example.com",
    "password": "TestPassword123!"
  }' \
  -k | jq -r '.accessToken')

# Функция для выполнения запроса
make_request() {
  local request_id=$1
  local start_time=$(date +%s%N)
  
  curl -s -X GET "$BASE_URL/api/accounts/catalog?page=1&pageSize=20" \
    -H "Authorization: Bearer $TOKEN" \
    -k > /dev/null
  
  local end_time=$(date +%s%N)
  local duration=$(( (end_time - start_time) / 1000000 ))
  
  echo "Запрос $request_id: ${duration}ms"
}

# Экспорт функции для использования в xargs
export -f make_request
export BASE_URL TOKEN

# Выполнение нагрузочного тестирования
seq 1 $TOTAL_REQUESTS | xargs -n 1 -P $CONCURRENT_REQUESTS -I {} bash -c 'make_request {}'

echo "✅ Нагрузочное тестирование завершено"
```

## 📝 Примечания

### Использование с самоподписанными сертификатами

Флаг `-k` используется для игнорирования ошибок SSL сертификата в development окружении.

### Форматирование JSON ответов

Для красивого форматирования JSON используйте `jq`:

```bash
curl -X GET https://localhost:7001/api/accounts/catalog \
  -H "Authorization: Bearer $TOKEN" \
  -k | jq '.'
```

### Сохранение ответов в файлы

```bash
curl -X GET https://localhost:7001/api/accounts/catalog \
  -H "Authorization: Bearer $TOKEN" \
  -k -o catalog_response.json
```

### Отправка файлов

```bash
curl -X POST https://localhost:7001/api/accounts/upload-image \
  -H "Authorization: Bearer $TOKEN" \
  -F "file=@image.jpg" \
  -k
```

### Установка таймаутов

```bash
curl -X GET https://localhost:7001/api/accounts/catalog \
  -H "Authorization: Bearer $TOKEN" \
  --connect-timeout 10 \
  --max-time 30 \
  -k
```###
 Создание листинга аккаунта (новый формат)

```bash
curl -X POST https://localhost:7001/api/accounts \
  -H "X-API-Key: your-api-key-here" \
  -H "Content-Type: application/json" \
  -d @add_account_to_marketplace_request.json \
  -k
```

**Или с inline JSON:**

```bash
curl -X POST https://localhost:7001/api/accounts \
  -H "X-API-Key: your-api-key-here" \
  -H "Content-Type: application/json" \
  -d '{
    "seller_id": "550e8400-e29b-41d4-a716-446655440000",
    "title": "Epic Fortnite Account with Rare Skins",
    "description": "High-level Fortnite account with exclusive skins",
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
    "epic_games_value": 300.0,
    "total_games": 5,
    "games": ["Fortnite", "Rocket League"],
    "epic_games_titles": ["Fortnite Battle Royale", "Rocket League"],
    "total_cost_rub": 150000.0,
    "total_cost_usd": 1500.0,
    "formatted_total_rub": "150,000 RUB",
    "formatted_total_usd": "$1,500.00",
    "screenshots": [],
    "tags": ["rare-skins", "high-level"],
    "is_negotiable": false,
    "is_featured": false
  }' \
  -k
```