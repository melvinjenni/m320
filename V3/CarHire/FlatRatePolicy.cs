namespace CarHire;

/// <summary>Simple daily rate: days * daily rate.</summary>
public class FlatRatePolicy : IPricingPolicy
{
    public string Name => "Flat rate";

    public decimal Calculate(IRentable vehicle, int days) => vehicle.DailyRate * days;
}
