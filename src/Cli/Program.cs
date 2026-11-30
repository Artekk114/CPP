using System;
using System.IO;
using System.Threading;
using Core;
using Core.Import;
using Core.Services;
using Core.Storage;

// Приклад: ініціалізація service (з InMemoryCatalogStore або сховищем) та dataPath
var store = new InMemoryCatalogStore();
var service = new CatalogService(store);
var dataPath = args.Length > 0 ? args[0] : Path.Combine("data", "sample.json");

using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    cts.Cancel();
};

try
{
    var added = await service.ImportAsync(new JsonCatalogImporter(), dataPath, cts.Token);
    Console.WriteLine($"Імпортовано записів: {added}");
}
catch (OperationCanceledException)
{
    Console.WriteLine("Імпорт скасовано.");
}
catch (DomainException ex)
{
    Console.WriteLine($"Дані відхилено: {ex.Message}");
}
catch (FileNotFoundException)
{
    Console.WriteLine($"Файл не знайдено: {dataPath}");
}
catch (IOException ex)
{
    Console.WriteLine($"Помилка читання файлу: {ex.Message}");
}