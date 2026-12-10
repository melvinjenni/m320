namespace FlightSchedule;

// A seat belongs to a flight (composition): only Flight creates seats.
public class Seat
{
    public string Number { get; set; }
    public Passenger? Passenger { get; set; }   // null = seat is free

    public Seat(string number)
    {
        Number = number;
        Passenger = null;
    }

    public bool IsFree()
    {
        return Passenger == null;
    }

    public void Assign(Passenger passenger)
    {
        Passenger = passenger;
    }

    public void Release()
    {
        Passenger = null;
    }
}
