using System.Linq;
using Core.Reports;
using Xunit;

namespace Core.Tests;

public sealed class ReportServiceTests
{
    [Theory]
    [InlineData(10, 2)]
    [InlineData(1, 0)]
    public void LowStock_CountsOnlyBelowThreshold(int threshold, int expected)
    {
        var actual = ReportService.LowStock(TestData.Items(), threshold).Count;
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void TopByQuantity_IsDeterministic()
    {
        var topSkus = ReportService.TopByQuantity(TestData.Items(), 2)
            .Select(line => line.Sku)
            .ToArray();

        Assert.Equal(new[] { "SKU-BIG", "SKU-MID" }, topSkus);
    }
}