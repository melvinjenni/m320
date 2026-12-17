namespace CarHire;

/// <summary>Calculates the rental cost for a vehicle.</summary>
public interface IPricingPolicy
{
    string Name { get; }
    decimal Calculate(IRentable vehicle, int days);
}
