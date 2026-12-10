# M320 – V2 Hospital Management – Using Polymorphism

## 1. Start

```
cd V2/Hospital
dotnet run
```

At the start there are seven sample cases (two outpatient, two inpatient, two surgery and one rehabilitation).

## 2. Classes

| Class | Own attributes | Duration (h) | Cost (CHF) |
|---|---|---|---|
| `Treatment` (superclass) | CaseId, PatientName, BaseCost, IsClosed | – | BaseCost |
| `OutpatientTreatment` | ConsultationCount | 0.5 × consultations | BaseCost + 150 × consultations |
| `InpatientTreatment` | StayDays | 24 × days | BaseCost + 650 × days |
| `Surgery` | SurgeryHours, MonitoringDays | SurgeryHours + 24 × days | BaseCost + 900 × surgery hour + 450 × day |
| `Rehabilitation` (extension) | SessionCount | 1.5 × sessions | BaseCost + 200 × sessions |

`Hospital` holds a `List<Treatment>` and offers the menu functions.

## 3. Where polymorphism is used

- The list in `Hospital` has the type `Treatment`, but contains objects of all subclasses.
- `treatment.Print()`, `CalculateCost()` and `CalculateDuration()` are `virtual` in the superclass and `override` in the subclasses. At runtime the method of the real object type runs (dynamic binding).
- `Hospital` has no `is`, `as` or `switch` on the type. So `Rehabilitation` was added without changing `Hospital`.
- The calculation rules live in the subclasses, not in `Hospital`.
