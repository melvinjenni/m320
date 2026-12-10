namespace FlightSchedule;

// A passenger exists on its own. Flights only hold a reference to it (aggregation).
public class Passenger
{
    public string Name { get; set; }
    public string PassportNumber { get; set; }

    public Passenger(string name, string passportNumber)
    {
        Name = name;
        PassportNumber = passportNumber;
    }

    public override string ToString()
    {
        return Name + " (" + PassportNumber + ")";
    }
}
