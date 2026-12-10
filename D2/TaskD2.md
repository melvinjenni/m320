# M320 – D2 Kompetenznachweis

Ein kleines C#-Konsolenprogramm zu **Flügen und Zeitplan**. Ein Flug hat mehrere Passagiere, der Zeitplan verwaltet alle Flüge.

Starten:

```
cd D2/FlightSchedule
dotnet run
```

Das Programm führt eine Demo aus: Passagiere hinzufügen und entfernen, Passagierliste ausgeben, Flüge nach Datum suchen, Fehlerfälle (voll, doppelt, Flug unbekannt).

## 1. Klassendiagramm

```mermaid
classDiagram
    Schedule o-- Flight : Aggregation
    Flight o-- Passenger : Aggregation
    Flight *-- Seat : Komposition
    Seat --> Passenger : Referenz
    Flight ..> TextWriter : Abhängigkeit

    class Schedule {
        +Add(flight)
        +Remove(number) bool
        +FindByNumber(number) Flight
        +FindByDate(date) Flights
        +AddPassenger(number, passenger)
        +RemovePassenger(number, passenger) bool
        +PrintPassengers(number, output)
    }
    class Flight {
        +string Number
        +string Destination
        +DateTime Departure
        +FreeSeats() int
        +AddPassenger(passenger)
        +RemovePassenger(passenger) bool
        +PrintPassengers(output)
    }
    class Seat {
        +string Number
        +IsFree() bool
        +Assign(passenger)
        +Release()
    }
    class Passenger {
        +string Name
        +string PassportNumber
    }
```

## 2. Welche HAT-Beziehungen verwende ich im Code?

| Beziehung | Wo im Code | Woran man es erkennt |
|---|---|---|
| **Abhängigkeit** (lose) | `Flight.PrintPassengers(TextWriter output)` | Der `TextWriter` ist nur Parameter. `Flight` speichert ihn nicht. |
| **Aggregation** | `Schedule` → `Flight` | `Flight` wird von aussen erstellt und mit `Add` übergeben. Das Objekt existiert auch ohne den Zeitplan. |
| **Aggregation** | `Flight` → `Passenger` | `Passenger` wird von aussen übergeben. Ein Passagier kann auf mehreren Flügen sein und existiert weiter, wenn er entfernt wird. |
| **Komposition** (starke Abhängigkeit) | `Flight` → `Seat` | `Flight` erstellt die Sitze selbst im Konstruktor (`new Seat(...)`). Niemand sonst hat eine Referenz darauf. Ohne Flug gibt es den Sitz nicht. |

### Aggregation und Komposition im Code unterscheiden

```csharp
// Aggregation: das Objekt kommt von aussen
public void AddPassenger(Passenger passenger) { ... }      // Flight bekommt den Passagier

// Komposition: das Objekt wird im Besitzer selbst erstellt
for (int i = 1; i <= seatCount; i++)
    _seats.Add(new Seat($"{i}A"));                          // Flight erstellt den Sitz
```

Test: Was passiert, wenn der Besitzer gelöscht wird?

- `schedule.Remove("LX200")`: Der Flug ist weg und damit auch seine Sitze. Die Passagiere (z.B. `anna`) gibt es weiterhin. Das sieht man am Ende der Demo.
- `flight.RemovePassenger(ben)`: Nur der Sitz wird frei. `ben` existiert weiter und kann einen anderen Flug buchen.

## 3. Wie wird ein Aufruf delegiert?

Ein Objekt macht die Arbeit nicht selbst, sondern gibt den Aufruf an ein anderes Objekt weiter:

```
Program → schedule.AddPassenger("LX100", anna)
            → Schedule sucht den Flug       → flight.AddPassenger(anna)
                                                → Flight sucht einen freien Sitz → seat.Assign(anna)
```

- `Schedule` kennt die Sitze nicht. Es sucht nur den Flug und delegiert.
- `Flight` weiss, welche Sitze frei sind, aber nicht wie ein Sitz belegt wird. Das macht `Seat.Assign`.
- Gleich funktioniert `PrintPassengers`: Schedule → Flight → Ausgabe.

Vorteil: Jede Klasse hat eine Aufgabe. Wenn sich das Belegen eines Sitzes ändert (z.B. Sitzklassen), muss nur `Seat` angepasst werden.

## 4. Welche HAT-Beziehungen werden wann verwendet?

| Beziehung | Wann verwenden | Szenario |
|---|---|---|
| **Abhängigkeit** (lose Koppelung) | Ein Objekt braucht ein anderes nur kurz, für eine Methode. | Eine Methode bekommt einen `TextWriter`, `Random` oder `DateTime` als Parameter. Die Ausgabe kann auf Konsole oder Datei wechseln, ohne die Klasse zu ändern. |
| **Assoziation** | Ein Objekt kennt ein anderes dauerhaft (Attribut), aber beide sind unabhängig. | Ein `Passenger` merkt sich seinen bevorzugten `Flight`. |
| **Aggregation** (schwache Bindung) | Ein Ganzes besteht aus Teilen, die auch allein existieren können oder geteilt werden. | Ein Zeitplan hat Flüge, ein Flug hat Passagiere, ein Team hat Spieler, eine Bibliothek hat Bücher. |
| **Komposition** (starke Abhängigkeit) | Die Teile gehören dem Ganzen und leben nicht ohne es. | Flug und Sitze, Haus und Räume, Bestellung und Bestellpositionen. Wird das Ganze gelöscht, sind die Teile auch weg. |

Faustregel: Wer erstellt das Teil? Wenn es von aussen kommt, ist es Aggregation. Wenn der Besitzer es selbst mit `new` erstellt und niemand sonst es hat, ist es Komposition. Wenn möglich so lose wie möglich koppeln, weil lose gekoppelte Klassen einfacher zu ändern und zu testen sind.
