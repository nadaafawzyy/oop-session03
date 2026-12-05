# Smart Delivery Management System

C# console application (OOP Assignment 03). It builds on Assignment 02 and adds polymorphism, method overloading, class relationships, and sealed classes and methods.

## Features

- **Polymorphism:** `EstimatedCost` and `PrintShipment()` are `virtual` in `Shipment` and overridden in the derived classes.
- **Method overloading:** two versions of `UpdateWeight()`:
  - `UpdateWeight(decimal newWeight)` updates the weight.
  - `UpdateWeight(decimal newWeight, decimal extraPackingWeight)` updates the weight after adding the packing weight.
- **Constructor chaining:** every derived class calls `base(...)`.
- **Aggregation:** `DeliveryCenter` has a `Driver`, and the driver exists independently of the center.
- **Composition:** every `Shipment` owns its `DeliveryAddress`.
- **Dynamic binding:** `PrintAllShipments()` and the `Shipment[]` loop call `PrintShipment()` and the correct override runs for each object.
- **Sealed class:** `CompletedShipment` cannot be inherited.
- **Sealed method:** `PriorityInternationalShipment` seals its override of `GenerateCustomsReport()`.

## Class Overview

| Class | Description |
|---|---|
| `Shipment` | Base class with the virtual `EstimatedCost` and `PrintShipment()` and the `UpdateWeight()` overloads |
| `StandardShipment` | Uses the inherited cost |
| `ExpressShipment` | Cost = DeliveryFee + (Weight × 5) + ExtraFee |
| `InternationalShipment` | Cost = DeliveryFee + (Weight × 5) + CustomsFee, with a virtual `GenerateCustomsReport()` |
| `PriorityInternationalShipment` | Inherits `InternationalShipment` and has a sealed `GenerateCustomsReport()` |
| `CompletedShipment` | Sealed class inheriting from `Shipment` |
| `DeliveryCenter` | Holds the shipments array, indexers, `AddShipment`, `RemoveShipment`, `PrintAllShipments` and a `Driver` |
| `Driver` | DriverId, FullName, PhoneNumber |
| `DeliveryAddress` | Struct with City, Street and BuildingNumber |
| `DeliveryHelper` | Static class with `PrintShipmentDetails(Shipment)` |

## How to Run

1. Open the project in Visual Studio.
2. Build the solution.
3. Run it with `Ctrl + F5`.

## Sample Output

- Standard Shipment: Estimated Cost = 95 EGP
- Express Shipment: Estimated Cost = 100 EGP
- International Shipment: Estimated Cost = 260 EGP
- Weight updates: 3 KG → 5 KG → 5.5 KG
