namespace PolicyPro.Services;

public class PremiumService
{
    // Core financial logic: Premium = Sum Insured × Policy Rate
    public decimal Calculate(decimal sumInsured, decimal rate)
    {
        return Math.Round(sumInsured * rate, 2);
    }

    // Monthly breakdown
    public decimal MonthlyPremium(decimal annualPremium)
    {
        return Math.Round(annualPremium / 12, 2);
    }
}