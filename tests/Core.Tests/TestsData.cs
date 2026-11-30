using System.Collections.Generic;
using Core.Domain;

namespace Core.Tests;

internal static class TestData
{
    public static IReadOnlyList<Product> Items() =>
    [
        Product.Create("id-1", "SKU-LOW1", "Болт М6", "шт", 2.50m, 3),
        Product.Create("id-2", "SKU-LOW2", "Гайка М6", "шт", 1.20m, 8),
        Product.Create("id-3", "SKU-MID",  "Кабель ВВГ", "м", 45.00m, 15),
        Product.Create("id-4", "SKU-BIG",  "Автомат 16А", "шт", 180.00m, 40)
    ];
}