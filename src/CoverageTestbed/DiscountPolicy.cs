namespace CoverageTestbed;

/// <summary>No test references it → 0% coverage, Weak band. Consistent (both agree it's untested) — no divergence.</summary>
public class DiscountPolicy
{
    public decimal Apply(decimal price, string tier) => tier switch
    {
        "gold" => price * 0.8m,
        "silver" => price * 0.9m,
        _ => price
    };
}
