using FlightSchedule;

Schedule schedule = new Schedule();

// Flights are created outside and handed to the schedule (aggregation)
schedule.Add(new Flight("LX100", "London", new DateTime(2026, 12, 10, 8, 30, 0), 3));
schedule.Add(new Flight("LX200", "Paris", new DateTime(2026, 12, 10, 14, 15, 0), 2));
schedule.Add(new Flight("LX300", "Rome", new DateTime(2026, 12, 11, 9, 0, 0), 2));

// Passengers exist without any flight (aggregation)
Passenger anna = new Passenger("Anna Meier", "X1001");
Passenger ben = new Passenger("Ben Keller", "X1002");
Passenger clara = new Passenger("Clara Frei", "X1003");

Console.WriteLine("--- Add passengers ---");
schedule.AddPassenger("LX100", anna);
schedule.AddPassenger("LX100", ben);
schedule.AddPassenger("LX200", anna);   // same passenger on a second flight
schedule.PrintPassengers("LX100", Console.Out);
schedule.PrintPassengers("LX200", Console.Out);

Console.WriteLine();
Console.WriteLine("--- Errors ---");

try
{
    schedule.AddPassenger("LX100", anna);   // already on this flight
}
catch (Exception ex)
{
    Console.WriteLine("Error: " + ex.Message);
}

schedule.AddPassenger("LX100", clara);

try
{
    schedule.AddPassenger("LX100", new Passenger("Dave Roth", "X1004"));   // flight is full
}
catch (Exception ex)
{
    Console.WriteLine("Error: " + ex.Message);
}

try
{
    schedule.AddPassenger("XX999", clara);   // unknown flight
}
catch (Exception ex)
{
    Console.WriteLine("Error: " + ex.Message);
}

Console.WriteLine();
Console.WriteLine("--- Remove a passenger (the passenger still exists) ---");
schedule.RemovePassenger("LX100", ben);
schedule.PrintPassengers("LX100", Console.Out);
Console.WriteLine("Ben still exists: " + ben);

Console.WriteLine();
Console.WriteLine("--- Search flights by date ---");
foreach (Flight flight in schedule.FindByDate(new DateTime(2026, 12, 10)))
{
    Console.WriteLine(flight);
}

Console.WriteLine();
Console.WriteLine("--- Remove a flight (seats are gone, passengers are not) ---");
schedule.Remove("LX200");
Console.WriteLine("Flights left: " + schedule.FlightCount());
Console.WriteLine("Anna still exists: " + anna);
