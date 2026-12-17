using CarHire;

// Demo data: a few cars in the repository
IRepository<IRentable> repository = new InMemoryRepository<IRentable>();
repository.Add(new Car(1, "VW Golf", 60m));
repository.Add(new Car(2, "Audi A4", 95m));
repository.Add(new Car(3, "Tesla Model 3", 120m));
repository.Add(new Car(4, "Fiat 500", 45m));

IPaymentGateway gateway = new ConsolePaymentGateway();
var service = new RentalService(repository, gateway);

// Interchangeable pricing policies
var policies = new List<IPricingPolicy> { new FlatRatePolicy(), new DiscountPolicy() };

while (true)
{
    Console.WriteLine();
    Console.WriteLine("=== Car Hire ===");
    Console.WriteLine("1) List cars");
    Console.WriteLine("2) Compare quotes for a car");
    Console.WriteLine("3) Rent a car");
    Console.WriteLine("4) Return a car");
    Console.WriteLine("0) Exit");
    Console.Write("> ");

    switch (Console.ReadLine()?.Trim())
    {
        case "1":
            ListCars();
            break;
        case "2":
            CompareQuotes();
            break;
        case "3":
            RentCar();
            break;
        case "4":
            ReturnCar();
            break;
        case "0":
            return;
        default:
            Console.WriteLine("Invalid choice.");
            break;
    }
}

void ListCars()
{
    foreach (var v in service.ListAll())
        Console.WriteLine($"  [{v.Id}] {v.Name,-15} CHF {v.DailyRate,6:F2}/day  {(v.IsAvailable ? "available" : "RENTED")}");
}

void CompareQuotes()
{
    int? id = ReadInt("Car id: ");
    int? days = ReadInt("Days: ");
    if (id is null || days is null || days <= 0) { Console.WriteLine("Invalid input."); return; }
    try
    {
        foreach (var p in policies)
            Console.WriteLine($"  {p.Name,-32} CHF {service.Quote(id.Value, days.Value, p):F2}");
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine(ex.Message);
    }
}

void RentCar()
{
    var available = service.ListAvailable().ToList();
    if (available.Count == 0) { Console.WriteLine("No cars available."); return; }

    Console.WriteLine("Available cars:");
    foreach (var v in available)
        Console.WriteLine($"  [{v.Id}] {v.Name} (CHF {v.DailyRate:F2}/day)");

    int? id = ReadInt("Car id: ");
    int? days = ReadInt("Days: ");
    if (id is null || days is null || days <= 0) { Console.WriteLine("Invalid input."); return; }

    Console.WriteLine("Pricing policy:");
    for (int i = 0; i < policies.Count; i++)
        Console.WriteLine($"  {i + 1}) {policies[i].Name}");
    int? choice = ReadInt("Choice: ");
    if (choice is null || choice < 1 || choice > policies.Count) { Console.WriteLine("Invalid input."); return; }

    Console.Write("Customer name: ");
    string customer = Console.ReadLine()?.Trim() ?? "";
    if (customer.Length == 0) { Console.WriteLine("Name required."); return; }

    bool ok = service.Rent(id.Value, customer, days.Value, policies[choice.Value - 1]);
    Console.WriteLine(ok ? "Car rented." : "Could not rent this car (unknown or not available).");
}

void ReturnCar()
{
    int? id = ReadInt("Car id: ");
    if (id is null) { Console.WriteLine("Invalid input."); return; }
    Console.WriteLine(service.Return(id.Value) ? "Car returned." : "This car is not currently rented.");
}

int? ReadInt(string prompt)
{
    Console.Write(prompt);
    return int.TryParse(Console.ReadLine(), out int n) ? n : null;
}
