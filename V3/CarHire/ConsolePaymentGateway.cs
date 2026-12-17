namespace CarHire;

/// <summary>Fake gateway: just prints the charge to the console.</summary>
public class ConsolePaymentGateway : IPaymentGateway
{
    public bool Charge(string customer, decimal amount)
    {
        Console.WriteLine($"  Charged {customer}: CHF {amount:F2}");
        return true;
    }
}
