namespace HospitalManagement;

/// <summary>
/// A treatment where the patient goes home the same day.
/// Duration: 0.5 hours per consultation. Cost: 150 CHF per consultation.
/// </summary>
public class OutpatientTreatment : Treatment
{
    /// <summary>The number of consultations.</summary>
    public int ConsultationCount { get; }

    /// <summary>Creates a new outpatient treatment.</summary>
    /// <param name="caseId">The unique id of the case.</param>
    /// <param name="patientName">The name of the patient.</param>
    /// <param name="baseCost">The base cost in CHF.</param>
    /// <param name="consultationCount">The number of consultations.</param>
    public OutpatientTreatment(int caseId, string patientName, double baseCost, int consultationCount)
        : base(caseId, patientName, baseCost)
    {
        ConsultationCount = consultationCount;
    }

    /// <summary>Base cost plus 150 CHF per consultation.</summary>
    /// <returns>The total cost in CHF.</returns>
    public override double CalculateCost()
    {
        return BaseCost + 150 * ConsultationCount;
    }

    /// <summary>0.5 hours per consultation.</summary>
    /// <returns>The duration in hours.</returns>
    public override double CalculateDuration()
    {
        return 0.5 * ConsultationCount;
    }

    /// <summary>Prints the common data and the outpatient data.</summary>
    public override void Print()
    {
        Console.WriteLine("[Outpatient]");
        base.Print();
        Console.WriteLine($"   Consultations: {ConsultationCount}");
        Console.WriteLine($"   Duration: {CalculateDuration():F1} h | Cost: {CalculateCost():F2} CHF");
    }
}
