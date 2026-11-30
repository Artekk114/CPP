using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Core.Import;
using Core.Services;
using Core.Storage;
using Xunit;

namespace Core.Tests;

public sealed class ImportTests
{
    [Fact]
    public async Task ImportAsync_WhenAlreadyCancelled_Throws()
    {
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        var service = new CatalogService(new InMemoryCatalogStore());

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => service.ImportAsync(new JsonCatalogImporter(), "any.json", cts.Token));
    }

    [Fact]
    public async Task ImportAsync_WithInvalidRecordInFile_ThrowsDomainException_AndCleansUp()
    {
        var tempPath = Path.Combine(Path.GetTempPath(), $"catalog-invalid-{Guid.NewGuid():N}.json");
        try
        {
            // Запис із некоректними даними (наприклад, порожній sku або від'ємна кількість)
            const string badJson = """
            [
              { "id": "p1", "sku": "SKU-OK", "name": "Шайба", "unit": "шт", "price": 1.0, "quantity": 5 },
              { "id": "p2", "sku": "", "name": "Брак", "unit": "шт", "price": 1.0, "quantity": -3 }
            ]
            """;
            await File.WriteAllTextAsync(tempPath, badJson);

            var service = new CatalogService(new InMemoryCatalogStore());

            var ex = await Assert.ThrowsAsync<DomainException>(
                () => service.ImportAsync(new JsonCatalogImporter(), tempPath));

            Assert.Contains("Запис 2", ex.Message);
        }
        finally
        {
            if (File.Exists(tempPath))
                File.Delete(tempPath);
        }
    }
}