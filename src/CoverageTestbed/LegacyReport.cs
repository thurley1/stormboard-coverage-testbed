namespace CoverageTestbed;

/// <summary>Also untested → 0% coverage. A larger uncovered surface to make the overall % clearly &lt; 100.</summary>
public class LegacyReport
{
    public string Render(int rows)
    {
        var sb = new System.Text.StringBuilder();
        for (var i = 0; i < rows; i++)
            sb.AppendLine($"row {i}");
        if (rows == 0)
            sb.AppendLine("(no rows)");
        return sb.ToString();
    }
}
