namespace CoverageTestbed;

/// <summary>Well-tested, well-asserted: high coverage + Good assertion band. No divergence expected.</summary>
public class PricingCalculator
{
    public decimal ApplyMarkup(decimal cost, decimal markupPercent)
    {
        if (cost < 0)
            throw new ArgumentOutOfRangeException(nameof(cost)); // deliberately left uncovered
        var markup = cost * (markupPercent / 100m);
        return cost + markup;
    }

    public decimal BulkPrice(decimal unitPrice, int quantity)
    {
        if (quantity <= 0)
            return 0m;
        var total = unitPrice * quantity;
        if (quantity >= 100)
            total *= 0.9m;
        else if (quantity >= 10)
            total *= 0.95m;
        return total;
    }
}
