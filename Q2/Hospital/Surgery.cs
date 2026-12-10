namespace HospitalManagement;

/// <summary>
/// A surgery with some days of monitoring afterwards.
/// Duration: surgery hours plus 24 hours per monitoring day.
/// Cost: 900 CHF per surgery hour plus 450 CHF per monitoring day.
/// </summary>
public class Surgery : Treatment
{
    /// <summary>The length of the surgery in hours.</summary>
    public double SurgeryHours { get; }

    /// <summary>The number of monitoring days after the surgery.</summary>
    public int MonitoringDays { get; }

    /// <summary>Creates a new surgery.</summary>
    /// <param name="caseId">The unique id of the case.</param>
    /// <param name="patientName">The name of the patient.</param>
    /// <param name="baseCost">The base cost in CHF.</param>
    /// <param name="surgeryHours">The length of the surgery in hours.</param>
    /// <param name="monitoringDays">The number of monitoring days.</param>
    public Surgery(int caseId, string patientName, double baseCost, double surgeryHours, int monitoringDays)
        : base(caseId, patientName, baseCost)
    {
        SurgeryHours = surgeryHours;
        MonitoringDays = monitoringDays;
    }

    /// <summary>Base cost plus 900 CHF per surgery hour plus 450 CHF per monitoring day.</summary>
    /// <returns>The total cost in CHF.</returns>
    public override double CalculateCost()
    {
        return BaseCost + 900 * SurgeryHours + 450 * MonitoringDays;
    }

    /// <summary>Surgery hours plus 24 hours per monitoring day.</summary>
    /// <returns>The duration in hours.</returns>
    public override double CalculateDuration()
    {
        return SurgeryHours + 24 * MonitoringDays;
    }

    /// <summary>Prints the common data and the surgery data.</summary>
    public override void Print()
    {
        Console.WriteLine("[Surgery]");
        base.Print();
        Console.WriteLine($"   Surgery hours: {SurgeryHours:F1} h | Monitoring days: {MonitoringDays}");
        Console.WriteLine($"   Duration: {CalculateDuration():F1} h | Cost: {CalculateCost():F2} CHF");
    }
}
