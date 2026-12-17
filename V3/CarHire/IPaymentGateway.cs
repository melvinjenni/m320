namespace CarHire;

/// <summary>Charges a customer.</summary>
public interface IPaymentGateway
{
    bool Charge(string customer, decimal amount);
}
