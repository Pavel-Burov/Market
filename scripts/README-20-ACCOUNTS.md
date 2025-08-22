# DatabaseSeeder Update: 20 Accounts Instead of 6

## Проблема
В таблице `accountListing` было только 6 аккаунтов из-за ограниченного набора данных в `DatabaseSeeder.cs`.

## Решение
Обновлен `DatabaseSeeder.cs` для генерации 20 аккаунтов с разнообразными данными:

### Изменения в DatabaseSeeder.cs:

1. **Увеличено количество аккаунтов** с 6 до 20
2. **Добавлено разнообразие типов**:
   - 11 Fortnite аккаунтов (с разным количеством скинов)
   - 9 Epic Games аккаунтов (с разными библиотеками игр)
3. **Улучшена генерация связанных данных**:
   - `FortniteAccountData` для каждого Fortnite аккаунта
   - `EpicAccountData` для каждого Epic Games аккаунта
   - `FortniteItem` для каждого Fortnite аккаунта

### Новые аккаунты включают:

#### Fortnite Accounts:
- Elite Account - 97 skins ($537.07)
- Elite Account - 68 skins ($321.27)
- Balanced Account - 18 skins ($89.45)
- Premium Account - 42 skins ($198.76)
- Budget Account - 7 skins ($34.12)
- Starter Account - 0 skins ($12.50)
- Balanced Account - 25 skins ($112.89)
- Premium Account - 55 skins ($245.67)
- Budget Account - 12 skins ($56.78)

#### Epic Games Accounts:
- Epic Store Game Library ($80.74)
- Epic Games Collector Edition ($110.82)
- Epic Games Premium Collection ($50.40)
- Epic Games Premium Collection ($107.87)
- Epic Games Indie Bundle ($45.23)
- Epic Premium Game Account ($78.91)
- Epic Games Collector Edition ($92.34)
- Epic Games Premium Collection ($156.78)
- Epic Games Indie Bundle ($67.45)
- Epic Premium Game Account ($89.12)
- Epic Games Collector Edition ($134.56)

## Как применить изменения:

### Вариант 1: Автоматическое перезаполнение
```powershell
# Запустить скрипт принудительного перезаполнения
.\scripts\force-reseed-database.ps1
```

### Вариант 2: Ручное перезаполнение
```powershell
# Установить переменную окружения
$env:FORCE_RESEED_DB = "true"

# Запустить приложение
dotnet run --project src/EpicGamesMarketplace.API
```

### Вариант 3: Очистка и перезапуск
```powershell
# Очистить базу данных
dotnet ef database drop --project src/EpicGamesMarketplace.Infrastructure

# Создать новую базу
dotnet ef database update --project src/EpicGamesMarketplace.Infrastructure

# Запустить приложение
dotnet run --project src/EpicGamesMarketplace.API
```

## Результат
После применения изменений в таблице `accountListing` будет **20 аккаунтов** вместо 6, с полными связанными данными для каждого аккаунта.

## Проверка
После перезаполнения проверьте:
1. Количество записей в `AccountListings` = 20
2. Количество записей в `FortniteAccountData` = 11
3. Количество записей в `EpicAccountData` = 9
4. Количество записей в `FortniteItems` > 100 (зависит от количества скинов)

## Файлы изменены:
- `src/EpicGamesMarketplace.Infrastructure/Data/DatabaseSeeder.cs` - основной файл с 20 аккаунтами
- `scripts/force-reseed-database.ps1` - скрипт для принудительного перезаполнения
- `scripts/README-20-ACCOUNTS.md` - эта документация
