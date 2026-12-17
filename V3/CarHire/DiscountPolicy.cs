namespace CarHire;

/// <summary>Cheaper after a certain number of days: 20% off every day from day 4 on.</summary>
public class DiscountPolicy : IPricingPolicy
{
    private const int FullPriceDays = 3;
    private const decimal DiscountFactor = 0.8m;

    public string Name => "Discount (20% off from day 4)";

    public decimal Calculate(IRentable vehicle, int days)
    {
        int fullDays = Math.Min(days, FullPriceDays);
        int discountedDays = Math.Max(0, days - FullPriceDays);
        return vehicle.DailyRate * fullDays + vehicle.DailyRate * DiscountFactor * discountedDays;
    }
}
