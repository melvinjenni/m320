namespace HospitalManagement;

/// <summary>
/// Manages all treatments in one list of type <see cref="Treatment"/>.
/// This class never checks the type of a treatment (no "is", "as" or "switch").
/// Polymorphism calls the right method of each subclass.
/// </summary>
public class Hospital
{
    private List<Treatment> _cases = new List<Treatment>();

    /// <summary>Adds a treatment to the hospital. A case id can only be used once.</summary>
    /// <param name="treatment">The treatment to add.</param>
    public void Add(Treatment treatment)
    {
        if (Find(treatment.CaseId) != null)
        {
            Console.WriteLine($"Case id {treatment.CaseId} already exists.");
            return;
        }
        _cases.Add(treatment);
    }

    /// <summary>Searches a treatment by its case id.</summary>
    /// <param name="caseId">The id to search for.</param>
    /// <returns>The treatment, or null if no treatment has this id.</returns>
    public Treatment? Find(int caseId)
    {
        foreach (Treatment treatment in _cases)
        {
            if (treatment.CaseId == caseId) return treatment;
        }
        return null;
    }

    /// <summary>Prints all treatments.</summary>
    public void PrintAll()
    {
        if (_cases.Count == 0)
        {
            Console.WriteLine("There are no cases.");
            return;
        }
        foreach (Treatment treatment in _cases)
        {
            treatment.Print();   // polymorphism: the Print() of the real type runs
        }
    }

    /// <summary>Searches a treatment by its case id and prints it.</summary>
    /// <param name="caseId">The id to search for.</param>
    public void PrintCase(int caseId)
    {
        Treatment? treatment = Find(caseId);
        if (treatment == null)
        {
            Console.WriteLine($"No case found with id {caseId}.");
            return;
        }
        treatment.Print();
    }

    /// <summary>Marks the treatment with this id as closed.</summary>
    /// <param name="caseId">The id of the case to close.</param>
    public void CloseCase(int caseId)
    {
        Treatment? treatment = Find(caseId);
        if (treatment == null)
        {
            Console.WriteLine($"No case found with id {caseId}.");
            return;
        }
        treatment.IsClosed = true;
        Console.WriteLine($"Case {caseId} is now closed.");
    }

    /// <summary>Prints all closed treatments and the sum of their costs.</summary>
    public void PrintClosedCases()
    {
        double totalCost = 0;
        int count = 0;

        foreach (Treatment treatment in _cases)
        {
            if (!treatment.IsClosed) continue;
            treatment.Print();
            totalCost += treatment.CalculateCost();   // polymorphism
            count++;
        }

        if (count == 0)
        {
            Console.WriteLine("There are no closed cases.");
            return;
        }
        Console.WriteLine($"Total cost of closed cases: {totalCost:F2} CHF");
    }

    /// <summary>Prints the sum of the duration of all open treatments.</summary>
    public void PrintOpenDuration()
    {
        double totalHours = 0;
        foreach (Treatment treatment in _cases)
        {
            if (!treatment.IsClosed) totalHours += treatment.CalculateDuration();   // polymorphism
        }
        Console.WriteLine($"Total duration of open cases: {totalHours:F1} h");
    }

    /// <summary>Prints the open treatment with the highest cost.</summary>
    public void PrintMostExpensiveOpenCase()
    {
        Treatment? mostExpensive = null;
        foreach (Treatment treatment in _cases)
        {
            if (treatment.IsClosed) continue;
            if (mostExpensive == null || treatment.CalculateCost() > mostExpensive.CalculateCost())
            {
                mostExpensive = treatment;
            }
        }

        if (mostExpensive == null)
        {
            Console.WriteLine("There are no open cases.");
            return;
        }
        mostExpensive.Print();
    }
}
