namespace CoverageTestbed.Tests;

// Smoke only — executes TaxCalculator but asserts nothing. This is the deliberate
// divergence: covered at runtime, Weak assertion band → ExecutedButWeaklyAsserted.
public class TaxCalculatorSmokeTests
{
    [Fact]
    public void RunsWithoutError()
    {
        var calc = new TaxCalculator();
        calc.AddTax(100m, 0.1m);
        calc.Compound(100m, 0.1m, 3);
    }
}
