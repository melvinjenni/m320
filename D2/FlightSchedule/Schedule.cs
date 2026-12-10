namespace FlightSchedule;

public class Schedule
{
    // Aggregation: the flights are created outside and only collected here.
    private List<Flight> flights = new List<Flight>();

    public int FlightCount()
    {
        return flights.Count;
    }

    public void Add(Flight flight)
    {
        flights.Add(flight);
    }

    public bool Remove(string number)
    {
        Flight? flight = FindByNumber(number);
        if (flight == null)
            return false;

        flights.Remove(flight);
        return true;
    }

    public Flight? FindByNumber(string number)
    {
        return flights.FirstOrDefault(f => f.Number == number);
    }

    public List<Flight> FindByDate(DateTime date)
    {
        return flights.Where(f => f.Departure.Date == date.Date)
                      .OrderBy(f => f.Departure)
                      .ToList();
    }

    // Delegation: the schedule only finds the flight and passes the call on.
    public void AddPassenger(string flightNumber, Passenger passenger)
    {
        Flight flight = GetFlight(flightNumber);
        flight.AddPassenger(passenger);
    }

    public bool RemovePassenger(string flightNumber, Passenger passenger)
    {
        Flight flight = GetFlight(flightNumber);
        return flight.RemovePassenger(passenger);
    }

    public void PrintPassengers(string flightNumber, TextWriter output)
    {
        Flight flight = GetFlight(flightNumber);
        flight.PrintPassengers(output);
    }

    private Flight GetFlight(string number)
    {
        Flight? flight = FindByNumber(number);
        if (flight == null)
            throw new Exception("Flight " + number + " not found");
        return flight;
    }
}
