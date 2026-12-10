namespace HospitalManagement;

/// <summary>
/// A treatment where the patient stays in the hospital.
/// Duration: 24 hours per day. Cost: 650 CHF per day.
/// </summary>
public class InpatientTreatment : Treatment
{
    /// <summary>The number of days the patient stays.</summary>
    public int StayDays { get; }

    /// <summary>Creates a new inpatient treatment.</summary>
    /// <param name="caseId">The unique id of the case.</param>
    /// <param name="patientName">The name of the patient.</param>
    /// <param name="baseCost">The base cost in CHF.</param>
    /// <param name="stayDays">The number of days the patient stays.</param>
    public InpatientTreatment(int caseId, string patientName, double baseCost, int stayDays)
        : base(caseId, patientName, baseCost)
    {
        StayDays = stayDays;
    }

    /// <summary>Base cost plus 650 CHF per day.</summary>
    /// <returns>The total cost in CHF.</returns>
    public override double CalculateCost()
    {
        return BaseCost + 650 * StayDays;
    }

    /// <summary>24 hours per day.</summary>
    /// <returns>The duration in hours.</returns>
    public override double CalculateDuration()
    {
        return 24 * StayDays;
    }

    /// <summary>Prints the common data and the inpatient data.</summary>
    public override void Print()
    {
        Console.WriteLine("[Inpatient]");
        base.Print();
        Console.WriteLine($"   Stay days: {StayDays}");
        Console.WriteLine($"   Duration: {CalculateDuration():F1} h | Cost: {CalculateCost():F2} CHF");
    }
}
