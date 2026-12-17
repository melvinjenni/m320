# M320 – M3 Interfaces im Klassendiagramm

Gewählte Beschreibung: **A – Kaffee-Bestellung** (C#)

## Beschreibung

Der Benutzer bestellt Kaffee-Sorten (z.B. Café misto, Café latte, Decaf) mit einer Anzahl. Die Bestellung wird aufgelistet und bestätigt. Danach wählt er die Zahlungsart (Kreditkarte, Postfinance oder Debit Card). Je nach Wahl wird ein anderer Service aufgerufen und zum Teil eine Gebühr zum Totalbetrag addiert.

## Klassen und Interfaces identifizieren

| Begriff | Umsetzung | Begründung |
|---|---|---|
| Kaffee-Sorte | Klasse `Coffee` | Sorten unterscheiden sich nur in Daten (Name, Preis), nicht im Verhalten. Eine Unterklasse pro Sorte wäre unnötig. |
| Bestellposition | Klasse `OrderItem` | Kaffee und Anzahl. |
| Bestellung | Klasse `Order` | Enthält die Positionen, berechnet den Totalbetrag. |
| Zahlungsart | **Interface `IPaymentMethod`** | Verhalten ist je nach Zahlungsart verschieden (anderer Service, andere Gebühr). Genau hier kommt später Neues dazu. |
| Konkrete Zahlungen | `CreditCardPayment`, `PostFinancePayment`, `DebitCardPayment` | Implementieren das Interface. |

## Klassendiagramm (flexibles Design mit Interface)

```mermaid
classDiagram
  direction LR

  class Coffee {
    -string name
    -decimal price
    +GetName() string
    +GetPrice() decimal
  }

  class OrderItem {
    -int quantity
    +GetSubtotal() decimal
  }

  class Order {
    -bool confirmed
    +AddItem(Coffee coffee, int quantity)
    +GetTotal() decimal
    +Confirm()
    +Pay(IPaymentMethod method) bool
  }

  class IPaymentMethod {
    <<interface>>
    +GetFee(decimal amount) decimal
    +Pay(decimal amount) bool
  }

  class CreditCardPayment {
    -string cardNumber
    +GetFee(decimal amount) decimal
    +Pay(decimal amount) bool
  }

  class PostFinancePayment {
    -string accountNumber
    +GetFee(decimal amount) decimal
    +Pay(decimal amount) bool
  }

  class DebitCardPayment {
    -string cardNumber
    +GetFee(decimal amount) decimal
    +Pay(decimal amount) bool
  }

  Order "1" *-- "1..*" OrderItem : besteht aus
  OrderItem "*" --> "1" Coffee : verweist auf
  Order ..> IPaymentMethod : verwendet

  IPaymentMethod <|.. CreditCardPayment
  IPaymentMethod <|.. PostFinancePayment
  IPaymentMethod <|.. DebitCardPayment
```

### Symbole

| Symbol | Bedeutung |
|---|---|
| `<<interface>>` | Kennzeichnet ein Interface (nur Methoden-Signaturen, keine Logik). |
| `<\|..` (gestrichelt, hohles Dreieck) | **Realisierung**: Die Klasse implementiert das Interface ("kann"-Beziehung). |
| `<\|--` (durchgezogen, hohles Dreieck) | **Vererbung**: IST-Beziehung. |
| `*--` (ausgefüllte Raute) | **Komposition**: HAT-Beziehung, Teil kann ohne Ganzes nicht existieren (`OrderItem` ohne `Order`). |
| `-->` (offener Pfeil) | **Assoziation**: HAT-Beziehung, lose (`OrderItem` kennt `Coffee`). |
| `..>` (gestrichelt, offener Pfeil) | **Abhängigkeit**: `Order` benutzt `IPaymentMethod` nur als Parameter. |

## Zum Vergleich: starre Struktur (Vererbung)

```mermaid
classDiagram
  class Payment {
    <<abstract>>
    +GetFee(decimal amount) decimal
    +Pay(decimal amount) bool
  }
  class CardPayment {
    -string cardNumber
  }
  class CreditCardPayment
  class DebitCardPayment
  class PostFinancePayment

  Payment <|-- CardPayment
  Payment <|-- PostFinancePayment
  CardPayment <|-- CreditCardPayment
  CardPayment <|-- DebitCardPayment
```

Probleme dieser Variante:

- Die Hierarchie legt fest, was "eine Karte" ist. Kommt z.B. **Twint** (keine Karte) oder **Apple Pay** (Karte und Handy) dazu, passt die Struktur nicht mehr.
- Unterklassen sind fest an die Oberklasse gebunden. Eine Änderung an `Payment` wirkt auf alle.
- `Order` müsste `Payment` kennen und würde an diese Hierarchie gebunden.

Beim Interface-Design ist `IPaymentMethod` nur ein Vertrag. Jede Klasse darf ihn beliebig umsetzen, unabhängig von einer Hierarchie.

## Wieso machen Interfaces den Code flexibler?

Neue Anforderung: **Twint** soll als Zahlungsart möglich sein.

1. Neue Klasse `TwintPayment : IPaymentMethod` schreiben.
2. Fertig. `Order`, `Coffee` und die bestehenden Zahlungsklassen bleiben **unverändert**.

`Order.Pay(IPaymentMethod method)` kennt nur das Interface, nicht die konkrete Klasse. Es ruft `method.GetFee(total)` und `method.Pay(total + fee)` auf, egal was dahinter steckt. Das entspricht dem Prinzip "gegen Interfaces programmieren" (und dem Open-Closed-Prinzip: offen für Erweiterung, geschlossen für Änderung). Auch das Testen wird einfacher, weil man eine Fake-Zahlungsart einsetzen kann.

```csharp
public interface IPaymentMethod
{
    decimal GetFee(decimal amount);
    bool Pay(decimal amount);
}

public bool Pay(IPaymentMethod method)
{
    decimal total = GetTotal();
    decimal fee = method.GetFee(total);
    return method.Pay(total + fee);
}
```

## Fragen zur Besprechung

**Wieso sind Interfaces häufig besser als eine Vererbung?**
Vererbung bindet eine Klasse fest an genau eine Oberklasse (in C# gibt es nur Einfachvererbung) und an deren Implementierung. Interfaces beschreiben nur *was* eine Klasse kann. Eine Klasse kann mehrere Interfaces umsetzen, und die Implementierungen sind austauschbar. Die Kopplung ist dadurch viel kleiner. Vererbung ist sinnvoll bei einer echten IST-Beziehung mit gemeinsamem Code, sonst ist "Komposition statt Vererbung" meist besser.

**Was bedeutet der Begriff "Deadly Diamond of Death"?**
Das Problem bei Mehrfachvererbung: Klasse `D` erbt von `B` und `C`, die beide von `A` erben. Hat `A` eine Methode, die `B` und `C` unterschiedlich überschreiben, ist unklar, welche Version `D` erbt. Das Vererbungsdiagramm sieht aus wie eine Raute (Diamant). C# verbietet deshalb Mehrfachvererbung von Klassen. Mit Interfaces entsteht das Problem nicht, weil sie keine Implementierung mitbringen (`D` muss die Methode selbst umsetzen).

```mermaid
classDiagram
  A <|-- B
  A <|-- C
  B <|-- D
  C <|-- D
```

**Wie stelle ich sicher, dass der Code flexibel erweitert werden kann?**
- Gegen Interfaces programmieren, nicht gegen konkrete Klassen (`IPaymentMethod` statt `CreditCardPayment`).
- Stellen, an denen sich Verhalten ändert, hinter ein Interface legen.
- Komposition ("hat") statt tiefer Vererbungshierarchien.
- Neue Funktionen durch neue Klassen ergänzen, ohne bestehende zu ändern.
