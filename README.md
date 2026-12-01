## Лабораторна робота №9 — Шляхи, JSON, конфігурація та секрети

### Призначення та шляхи даних
* Застосунок формує шляхи незалежно від поточного робочого каталогу через `AppContext.BaseDirectory`, `Path.Combine` та `Path.GetFullPath` (з автоматичним створенням каталогу через `Directory.CreateDirectory`).
* За замовчуванням сховище каталогу складу зберігається у файлі `data/catalog.json` поруч із бінарним файлом збірки.

### Профілі та джерела конфігурації
Конфігурація збирається через `Microsoft.Extensions.Configuration` у такому порядку пріоритету (від нижчого до вищого):
1. `appsettings.json` (базові налаштування).
2. `appsettings.{EnvironmentName}.json` (перевизначення для середовища, наприклад `appsettings.Development.json`).
3. `dotnet user-secrets` (локальні секрети розробника, не потрапляють у Git).
4. Змінні середовища з префіксом `CROSSAPP_` (та окрема змінна `CROSSAPP_DATA_PATH` для каталогу даних).
5. Аргументи командного рядка (`--Ключ:Підключ=Значення`).

### Ключі конфігурації та секретів

| Ключ | Джерело / Приклад | Призначення |
| :--- | :--- | :--- |
| `EnvironmentName` | `appsettings.json`, `CROSSAPP_ENVIRONMENT` | Назва активного середовища (за замовчуванням `Development`) |
| `Storage:DataPath` | `appsettings.json`, `CROSSAPP_DATA_PATH`, `CROSSAPP_Storage__DataPath` | Каталог зберігання даних (відносний до `AppContext.BaseDirectory` або абсолютний шлях) |
| `Storage:FileName` | `appsettings.json`, `CROSSAPP_Storage__FileName`, `--Storage:FileName=...` | Назва JSON-файлу сховища (за замовчуванням `catalog.json`) |
| `Integration:ApiKey` | `dotnet user-secrets` (`dotnet user-secrets set "Integration:ApiKey" "..."`) | Секретний ключ інтеграції; у виводі показується лише наявність і довжина |

### Атомарний запис та формат JSON
* `FileCatalogStore` записує дані спочатку у тимчасовий файл `<path>.tmp`, а потім переносить його у цільовий файл через `File.Move(tmpPath, _path, overwrite: true)`.
* Серіалізація виконується у `camelCase` з відступами (`WriteIndented = true`) та `JavaScriptEncoder.UnsafeRelaxedJsonEscaping`, щоб кирилиця в JSON зберігалася читабельно без `\uXXXX`.

### Приклади запуску

**PowerShell:**
```powershell
# Базовий запуск з кореня репозиторію
dotnet run --project src/Cli

# Перевизначення каталогу даних через CROSSAPP_DATA_PATH
$env:CROSSAPP_DATA_PATH = "C:\Temp\CrossAppTest"
dotnet run --project src/Cli
Remove-Item Env:CROSSAPP_DATA_PATH

# Перевизначення через аргумент командного рядка
dotnet run --project src/Cli -- --Storage:FileName=custom_items.json