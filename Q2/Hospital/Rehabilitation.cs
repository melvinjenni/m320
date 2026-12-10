namespace HospitalManagement;

/// <summary>
/// A rehabilitation with therapy sessions.
/// It was added later as an extension. The Hospital class did not need any change.
/// Duration: 1.5 hours per session. Cost: 200 CHF per session.
/// </summary>
public class Rehabilitation : Treatment
{
    /// <summary>The number of therapy sessions.</summary>
    public int SessionCount { get; }

    /// <summary>Creates a new rehabilitation.</summary>
    /// <param name="caseId">The unique id of the case.</param>
    /// <param name="patientName">The name of the patient.</param>
    /// <param name="baseCost">The base cost in CHF.</param>
    /// <param name="sessionCount">The number of therapy sessions.</param>
    public Rehabilitation(int caseId, string patientName, double baseCost, int sessionCount)
        : base(caseId, patientName, baseCost)
    {
        SessionCount = sessionCount;
    }

    /// <summary>Base cost plus 200 CHF per session.</summary>
    /// <returns>The total cost in CHF.</returns>
    public override double CalculateCost()
    {
        return BaseCost + 200 * SessionCount;
    }

    /// <summary>1.5 hours per session.</summary>
    /// <returns>The duration in hours.</returns>
    public override double CalculateDuration()
    {
        return 1.5 * SessionCount;
    }

    /// <summary>Prints the common data and the rehabilitation data.</summary>
    public override void Print()
    {
        Console.WriteLine("[Rehabilitation]");
        base.Print();
        Console.WriteLine($"   Sessions: {SessionCount}");
        Console.WriteLine($"   Duration: {CalculateDuration():F1} h | Cost: {CalculateCost():F2} CHF");
    }
}
