# M320 – V3 Serie C – Car Hire – Using Interfaces

Car Hire console app that uses interfaces so parts can be swapped.

## Start

```
cd V3/CarHire
dotnet run
```

## Structure

| Type | Task |
|---|---|
| `IRentable` | A vehicle that can be rented (availability, daily rate) |
| `IPricingPolicy` | Calculates the rental cost |
| `IPaymentGateway` | Charges the customer |
| `IRepository<T>` | Stores and retrieves objects |
| `Car` | Implements `IRentable` |
| `FlatRatePolicy` | Days * daily rate |
| `DiscountPolicy` | 20% off from day 4 on |
| `ConsolePaymentGateway` | Fake payment, prints the charge |
| `InMemoryRepository<T>` | List-based repository |
| `RentalService` | Lists available cars, rents, returns. Uses only interfaces |

## Acceptance criteria

- Interfaces are defined and used throughout (`RentalService` only knows interfaces).
- Two interchangeable `IPricingPolicy` implementations; menu option 2 shows both quotes for the same car.
- Renting a car makes it unavailable until it is returned (menu options 3 and 4).
