namespace CarHire;

/// <summary>A vehicle that can be rented.</summary>
public interface IRentable
{
    int Id { get; }
    string Name { get; }
    decimal DailyRate { get; }
    bool IsAvailable { get; }
    void MarkRented();
    void MarkReturned();
}
