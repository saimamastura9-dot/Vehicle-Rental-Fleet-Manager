# Vehicle Rental Fleet Manager

**Course:** Object Oriented Programming 2 (C#) - Lab 06
**Student:** Mastura Saima
**ID:** 24-59783-3
**University:** American International University-Bangladesh (AIUB)

A Windows Forms desktop application (C#) that manages a small vehicle rental fleet. Cars and bikes can be added, edited, deleted, searched and priced for any number of rental days. The project is built to show the four OOP pillars: **abstraction, inheritance, polymorphism and encapsulation**.

---

## Screenshots

> Put your own screenshots in the repository with these file names.

| Screen | File |
|---|---|
| Main screen with the starting 7 vehicles | `screenshot-1-main.png` |
| Adding a vehicle | `screenshot-2-add.png` |
| Validation / duplicate error message | `screenshot-3-error.png` |
| Search result (for example "bike") | `screenshot-4-search.png` |
| Rental quote | `screenshot-5-quote.png` |

## Screenshots

### 1. Main Screen
![Main Screen](Main.png)

### 2. Add Vehicle
![Add Vehicle](Add.png)

### 3. Error Message
![Error Message](Validation.png)

### 4. Rental Quote
![Rental Quote](Quote.png)

---

## Features

- **Add** a new Car or Bike (Car/Bike chosen with radio buttons; the Seats box is enabled for a Car, the Engine CC box for a Bike)
- **Update** an existing vehicle (click a row in the grid, change values, press Update)
- **Delete** a vehicle (with a Yes/No confirmation)
- **Clear** the input form
- **Search** (LINQ) by registration number, model or type; the grid filters while you type
- **Availability counter:** label such as `Available: 5 of 7 vehicles`
- **Rental quote:** pick a vehicle, choose the number of days, press **Quote** to see the total price
- **Validation:** wrong input is rejected by the classes and shown to the user in a message box

## Business rules (all inside the classes, not in the form)

| Rule | Where |
|---|---|
| RegNo and Model cannot be empty | `Vehicle` setters |
| Daily rate must be greater than 0 | `Vehicle.DailyRate` |
| Car seats must be between 2 and 12 | `Car.Seats` |
| Bike engine must be between 50 and 2000 cc | `Bike.EngineCC` |
| Rental days must be at least 1 | `Vehicle.RentFor` |
| Car with more than 5 seats pays +500 Tk per day | `Car.RentFor` |
| Bike rented for 7 or more days gets a 10% discount | `Bike.RentFor` |
| Duplicate RegNo is not allowed | `Fleet.Add` |
| Update/Delete of an unknown RegNo throws an error | `Fleet.Update`, `Fleet.Remove` |

## OOP concepts used

| Concept | How it is used |
|---|---|
| **Abstraction** | `Vehicle` is an abstract class with abstract members `Type` and `Details` (a plain Vehicle cannot be created) |
| **Inheritance** | `Car : Vehicle` and `Bike : Vehicle` |
| **Polymorphism** | `RentFor(int days)` is `virtual` in `Vehicle` and overridden in `Car` and `Bike`; the Quote button calls `RentFor` on a `Vehicle` and the correct version runs |
| **Encapsulation** | Private fields with public properties that validate in their setters |
| **Collections / data binding** | `BindingList<Vehicle>` bound to the `DataGridView` through a `BindingSource` |
| **LINQ** | Search and availability count in `Fleet` |
| **Exception handling** | Setters and `Fleet` throw exceptions; the form catches them and shows a message |

## Class overview

```
Vehicle (abstract)
  - RegNo, Model, DailyRate, IsAvailable
  - abstract Type, abstract Details
  - virtual RentFor(days)
      |-- Car   : Seats      -> RentFor adds 500 Tk/day if Seats > 5
      |-- Bike  : EngineCC   -> RentFor gives 10% discount if days >= 7

Fleet
  - BindingList<Vehicle> Items
  - Add, Update, Remove, Find, Search, AvailableCount

Form1 (Windows Form)
  - DataGridView, input controls, buttons, search box, labels
```

## Project files

| File | Purpose |
|---|---|
| `Vehicle.cs` | Abstract base class |
| `Car.cs` | Car class |
| `Bike.cs` | Bike class |
| `Fleet.cs` | Collection and operations on vehicles |
| `Form1.cs` | Form logic (button and grid events) |
| `Form1.Designer.cs` | Form design (controls and layout) |
| `Program.cs` | Program entry point |
| `schema.sql` | Database schema of the data model |
| `README.md` | This file |

## Database schema

The program keeps its data in memory, so there is no live database. The relational equivalent of the data model is in [`schema.sql`](schema.sql): one `Vehicles` table with a `VehicleType` column (`Car` or `Bike`), `Seats` for cars and `EngineCC` for bikes, plus `CHECK` constraints for the same rules the classes enforce.

| Column | Type | Notes |
|---|---|---|
| RegNo | VARCHAR(20) | Primary key |
| Model | VARCHAR(60) | Required |
| DailyRate | DECIMAL(10,2) | Greater than 0 |
| IsAvailable | BIT | Default 1 |
| VehicleType | VARCHAR(4) | `Car` or `Bike` |
| Seats | INT | Only for Car, 2 to 12 |
| EngineCC | INT | Only for Bike, 50 to 2000 |

## How to run

**Requirements:** Windows, Visual Studio 2022 or later with the *.NET desktop development* workload.

1. Create a new **Windows Forms App** project in Visual Studio (C#).
2. Copy all `.cs` files from this repository into the project (replace the default `Form1.cs`, `Form1.Designer.cs`, `Program.cs`). Keep the namespace the same as your project name, or change `Lab06_24_59783_3_i` in every file.
3. Press **F5**.

The form opens with 7 starting vehicles (5 available).

## Test cases

| Action | Expected result |
|---|---|
| Add a vehicle with daily rate 0 | Message: "Daily rate must be greater than 0." |
| Add a vehicle with an existing RegNo | Message: "A vehicle with RegNo ... already exists." |
| Quote `DHA-1002` (7 seats, 5000 Tk) for 3 days | 5000 x 3 + 500 x 3 = **16,500.00 Tk** |
| Quote `BKE-2001` (1200 Tk) for 7 days | 1200 x 7 = 8400, minus 10% = **7,560.00 Tk** |
| Quote `DHA-1001` (4 seats, 3500 Tk) for 2 days | **7,000.00 Tk** |
| Type `bike` in the search box | Only the 3 bikes are shown |
| Delete a vehicle | Confirmation box; the vehicle is removed and the counter updates |
