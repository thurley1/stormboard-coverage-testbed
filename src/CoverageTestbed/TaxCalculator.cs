namespace CoverageTestbed;

/// <summary>
/// Exercised by a smoke test that asserts nothing → covered at runtime but Weak assertion
/// band. StormBoard should flag this as an ExecutedButWeaklyAsserted divergence.
/// </summary>
public class TaxCalculator
{
    public decimal AddTax(decimal amount, decimal rate) => amount + (amount * rate);

    public decimal Compound(decimal amount, decimal rate, int periods)
    {
        var result = amount;
        for (var i = 0; i < periods; i++)
            result = AddTax(result, rate);
        return result;
    }
}
