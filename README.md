# WSUniversalLib

Подключаемая библиотека классов (`.NET Framework 4.7.2`, `Class Library`) для расчёта объёма закупки товаров с учётом скидки, коэффициента категории и доли страхового запаса поставщика.

## Структура проекта

* `Calculation.cs` — класс `WSUniversalLib.Calculation` с методом `GetQuantityForOrder`.
* `WSUniversalLib.csproj` — файл проекта MSBuild (`.NET Framework 4.7.2`).

## API

```csharp
public int GetQuantityForOrder(int categoryId, int supplierId, int count, float price, float discount)
```

### Правила валидации

Возвращает `-1`, если:
* `count <= 0` или `price <= 0`;
* `discount < 0` или `discount >= 100`;
* `categoryId` не равен `1` или `2`;
* `supplierId` не равен `1` или `2`.

### Коэффициенты и потери

* **Категории (`GetCategoryCoefficient`):** `1` → `2.3`, `2` → `4.5`.
* **Поставщики (`GetSupplierLossPercent`):** `1` → `0.001` (0,1%), `2` → `0.005` (0,5%).
* **Формула:** `discountedPrice = price * (1.0 - discount / 100.0)`, `baseVolume = count * discountedPrice * categoryCoefficient`, результат `(int)Math.Ceiling(baseVolume / (1.0 - lossPercent))`.

### Пример расчёта

Для `categoryId = 1`, `supplierId = 1`, `count = 15`, `price = 200`, `discount = 10` метод возвращает `6217`.

## Сборка

Откройте `WSUniversalLib.csproj` в Visual Studio и выполните сборку (`Debug` / `Release`) для получения `WSUniversalLib.dll`.
