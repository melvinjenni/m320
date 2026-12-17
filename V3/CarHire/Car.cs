namespace CarHire;

public class Car : IRentable
{
    public int Id { get; }
    public string Name { get; }
    public decimal DailyRate { get; }
    public bool IsAvailable { get; private set; } = true;

    public Car(int id, string name, decimal dailyRate)
    {
        Id = id;
        Name = name;
        DailyRate = dailyRate;
    }

    public void MarkRented() => IsAvailable = false;
    public void MarkReturned() => IsAvailable = true;
}
