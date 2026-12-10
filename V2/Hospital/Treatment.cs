namespace HospitalManagement;

/// <summary>
/// Base class for all treatments. It holds the data every treatment has.
/// Subclasses override the calculation methods with their own rules.
/// </summary>
public class Treatment
{
    /// <summary>The unique id of the case.</summary>
    public int CaseId { get; }

    /// <summary>The name of the patient.</summary>
    public string PatientName { get; }

    /// <summary>The base cost of the treatment in CHF.</summary>
    public double BaseCost { get; }

    /// <summary>True if the case is closed, false if it is still open.</summary>
    public bool IsClosed { get; set; }

    /// <summary>Creates a new open treatment.</summary>
    /// <param name="caseId">The unique id of the case.</param>
    /// <param name="patientName">The name of the patient.</param>
    /// <param name="baseCost">The base cost in CHF.</param>
    public Treatment(int caseId, string patientName, double baseCost)
    {
        CaseId = caseId;
        PatientName = patientName;
        BaseCost = baseCost;
        IsClosed = false;
    }

    /// <summary>Calculates the total cost. By default this is only the base cost.</summary>
    /// <returns>The total cost in CHF.</returns>
    public virtual double CalculateCost()
    {
        return BaseCost;
    }

    /// <summary>Calculates the duration. By default this is 0.</summary>
    /// <returns>The duration in hours.</returns>
    public virtual double CalculateDuration()
    {
        return 0;
    }

    /// <summary>
    /// Prints the data every treatment has.
    /// Subclasses call base.Print() first and then print their own data.
    /// </summary>
    public virtual void Print()
    {
        string status = IsClosed ? "closed" : "open";
        Console.WriteLine($"Case {CaseId} | {PatientName} | {status}");
        Console.WriteLine($"   Base cost: {BaseCost:F2} CHF");
    }
}
