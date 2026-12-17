namespace CarHire;

/// <summary>Business logic. Depends only on interfaces.</summary>
public class RentalService
{
    private readonly IRepository<IRentable> _vehicles;
    private readonly IPaymentGateway _payment;

    public RentalService(IRepository<IRentable> vehicles, IPaymentGateway payment)
    {
        _vehicles = vehicles;
        _payment = payment;
    }

    public IEnumerable<IRentable> ListAvailable() => _vehicles.GetAll().Where(v => v.IsAvailable);

    public IEnumerable<IRentable> ListAll() => _vehicles.GetAll();

    public decimal Quote(int vehicleId, int days, IPricingPolicy policy)
    {
        var vehicle = _vehicles.GetById(vehicleId) ?? throw new InvalidOperationException("Vehicle not found.");
        return policy.Calculate(vehicle, days);
    }

    public bool Rent(int vehicleId, string customer, int days, IPricingPolicy policy)
    {
        var vehicle = _vehicles.GetById(vehicleId);
        if (vehicle is null || !vehicle.IsAvailable || days <= 0)
            return false;

        decimal price = policy.Calculate(vehicle, days);
        if (!_payment.Charge(customer, price))
            return false;

        vehicle.MarkRented();
        return true;
    }

    public bool Return(int vehicleId)
    {
        var vehicle = _vehicles.GetById(vehicleId);
        if (vehicle is null || vehicle.IsAvailable)
            return false;

        vehicle.MarkReturned();
        return true;
    }
}
