namespace CoverageTestbed.Tests;

// Thoroughly asserted — PricingCalculator should read as high coverage + Good assertion band.
public class PricingCalculatorTests
{
    private readonly PricingCalculator _calc = new();

    [Fact]
    public void ApplyMarkup_AddsPercentage()
    {
        Assert.Equal(110m, _calc.ApplyMarkup(100m, 10m));
        Assert.Equal(100m, _calc.ApplyMarkup(100m, 0m));
    }

    [Fact]
    public void BulkPrice_AppliesTierDiscounts()
    {
        Assert.Equal(0m, _calc.BulkPrice(5m, 0));
        Assert.Equal(50m, _calc.BulkPrice(10m, 5));
        Assert.Equal(95m, _calc.BulkPrice(10m, 10));
        Assert.Equal(900m, _calc.BulkPrice(10m, 100));
    }
}
