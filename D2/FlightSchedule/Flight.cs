namespace FlightSchedule;

public class Flight
{
    public string Number { get; set; }
    public string Destination { get; set; }
    public DateTime Departure { get; set; }

    // Composition: the seats are created in this class and belong to the flight.
    private List<Seat> seats = new List<Seat>();

    public Flight(string number, string destination, DateTime departure, int seatCount)
    {
        Number = number;
        Destination = destination;
        Departure = departure;

        for (int i = 1; i <= seatCount; i++)
        {
            seats.Add(new Seat(i + "A"));   // new Seat(...) only happens here
        }
    }

    public int FreeSeats()
    {
        return seats.Count(s => s.IsFree());
    }

    // Aggregation: the passenger comes from outside, the flight only uses it.
    // Delegation: the flight finds a free seat and gives the work to the seat.
    public void AddPassenger(Passenger passenger)
    {
        if (HasPassenger(passenger))
            throw new Exception(passenger.Name + " is already on flight " + Number);

        Seat? freeSeat = seats.FirstOrDefault(s => s.IsFree());
        if (freeSeat == null)
            throw new Exception("Flight " + Number + " is full");

        freeSeat.Assign(passenger);
    }

    public bool RemovePassenger(Passenger passenger)
    {
        Seat? seat = seats.FirstOrDefault(s => s.Passenger == passenger);
        if (seat == null)
            return false;

        seat.Release();
        return true;
    }

    public bool HasPassenger(Passenger passenger)
    {
        return seats.Any(s => s.Passenger == passenger);
    }

    // Dependency: the writer is only a parameter, the flight does not store it.
    public void PrintPassengers(TextWriter output)
    {
        output.WriteLine(this + " (" + FreeSeats() + " seats free)");
        foreach (Seat seat in seats.Where(s => !s.IsFree()))
        {
            output.WriteLine("  " + seat.Number + ": " + seat.Passenger);
        }
    }

    public override string ToString()
    {
        return Number + " to " + Destination + ", " + Departure.ToString("dd.MM.yyyy HH:mm");
    }
}
