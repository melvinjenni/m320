using HospitalManagement;

/// <summary>Console menu to work with the hospital.</summary>
class Program
{
    static Hospital hospital = new Hospital();

    /// <summary>Adds the sample data and runs the menu until the user enters 0.</summary>
    static void Main()
    {
        AddSampleData();

        bool running = true;
        while (running)
        {
            Console.WriteLine();
            Console.WriteLine("1 Print all cases");
            Console.WriteLine("2 Find case by id");
            Console.WriteLine("3 Close case");
            Console.WriteLine("4 Closed cases + total cost");
            Console.WriteLine("5 Total duration of open cases");
            Console.WriteLine("6 Most expensive open case");
            Console.WriteLine("0 Exit");
            Console.Write("> ");
            string? choice = Console.ReadLine();

            if (choice == "1") hospital.PrintAll();
            else if (choice == "2") hospital.PrintCase(ReadId());
            else if (choice == "3") hospital.CloseCase(ReadId());
            else if (choice == "4") hospital.PrintClosedCases();
            else if (choice == "5") hospital.PrintOpenDuration();
            else if (choice == "6") hospital.PrintMostExpensiveOpenCase();
            else if (choice == "0") running = false;
            else Console.WriteLine("Unknown option.");
        }
    }

    /// <summary>Asks the user for a case id.</summary>
    /// <returns>The id, or -1 if the input is not a number (no case has id -1).</returns>
    static int ReadId()
    {
        Console.Write("Case id: ");
        if (int.TryParse(Console.ReadLine(), out int id)) return id;
        return -1;
    }

    /// <summary>Adds two cases of each original type and one rehabilitation case.</summary>
    static void AddSampleData()
    {
        hospital.Add(new OutpatientTreatment(1, "Anna Meier", 100, 3));
        hospital.Add(new OutpatientTreatment(2, "Ben Keller", 80, 5));
        hospital.Add(new InpatientTreatment(3, "Clara Frei", 500, 4));
        hospital.Add(new InpatientTreatment(4, "David Roth", 500, 10));
        hospital.Add(new Surgery(5, "Eva Huber", 1000, 2.5, 3));
        hospital.Add(new Surgery(6, "Felix Graf", 1200, 4, 1));
        hospital.Add(new Rehabilitation(7, "Greta Lang", 300, 12));
    }
}
