#region Part01:TheoreticalQuestions
//Question 1
/* a)
 overloading : it is using Same method name, different parameters 
overriding : gives a new implementation of a base class method with the same signature 
should use "virtual" keyword
 */

/*b)
 * Static binding: The compiler decides which method to call at compile time, based on the reference type. It is used for overloaded methods, non-virtual methods, static methods, and private methods.
* Dynamic binding: The decision happens at runtime, based on the actual object type. It is used for virtual/abstract methods that are overridden.
 */


//Question 2
/*
 a)
 prevents inheritance
 */

/*b)
 	Sealed class:
Blocks the entire class from being inherited,
Inheritance Not allowed at all,


    Sealed method
Blocks one method from being overridden further,
 the class can still be inherited ,only an overriding method can be sealed
 */
/*c)
 No. A sealed method cannot be overridden by any further derived class.
 */

#endregion



using oop_session03;

void separator()
{
    Console.WriteLine(new string('=', 42));
}

// a. Create a Driver
Driver driver = new Driver(1, "Ahmed Mohamed", "01012345678");

// b. Create a DeliveryCenter
DeliveryCenter center = new DeliveryCenter();
center.CenterName = "Main Center";

// c. Assign the Driver to the DeliveryCenter
center.Driver = driver;

// d, e, f. Create the shipments
StandardShipment std = new StandardShipment("SH001", "Laptop", 3, 80, new DeliveryAddress("Alexandria", "Corniche", 10));
ExpressShipment exp = new ExpressShipment("SH002", "Mobile Phone", 2, 60, new DeliveryAddress("Cairo", "Tahrir", 5), 30);
InternationalShipment intl = new InternationalShipment("SH003", "Television", 8, 120, new DeliveryAddress("Berlin", "Main Street", 7), "Germany", 100);

// g. Add all shipments to the DeliveryCenter
center.AddShipment(std);
center.AddShipment(exp);
center.AddShipment(intl);

// h. Print all shipments using PrintAllShipments()
separator();
Console.WriteLine("Delivery Center");
separator();
Console.WriteLine($"Driver : {center.Driver?.FullName}");
Console.WriteLine(new string('-', 42));
center.PrintAllShipments();

// i. DeliveryHelper for each shipment
separator();
Console.WriteLine("Printing Using DeliveryHelper...");
DeliveryHelper.PrintShipmentDetails(std);
Console.WriteLine("Standard Shipment Printed Successfully.");
DeliveryHelper.PrintShipmentDetails(exp);
Console.WriteLine("Express Shipment Printed Successfully.");
DeliveryHelper.PrintShipmentDetails(intl);
Console.WriteLine("International Shipment Printed Successfully.");

// j. Both versions of UpdateWeight()
separator();
Console.WriteLine("Updating Weight...");
Console.WriteLine($"Original Weight : {std.Weight} KG");
std.UpdateWeight(5);
Console.WriteLine($"Updated Weight : {std.Weight} KG");
std.UpdateWeight(5, 0.5m);
Console.WriteLine($"Updated Weight After Packing : {std.Weight} KG");

// k. Shipment[] with mixed types
separator();
Console.WriteLine("Printing Using Shipment[]...");
Shipment[] shipments = { std, exp, intl };
foreach (Shipment s in shipments)
{
    s.PrintShipment();   // dynamic binding
    Console.WriteLine(new string('-', 42));
}

// l. Sealed class and sealed method
separator();
CompletedShipment completed = new CompletedShipment("SH004", "Books", 2, 50, new DeliveryAddress("Alexandria", "Corniche", 3));
completed.PrintShipment();

PriorityInternationalShipment priority = new PriorityInternationalShipment("SH005", "Camera", 1, 100, new DeliveryAddress("Paris", "Rue 1", 2), "France", 50);
priority.GenerateCustomsReport();

// class MyShipment : CompletedShipment { }                  // Error: CompletedShipment is sealed
// class Other : PriorityInternationalShipment {
//     public override void GenerateCustomsReport() { }      // Error: the method is sealed
// }
separator();