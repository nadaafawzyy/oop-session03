#region Part01:TheoreticalQuestions
//Question 1


#endregion



#region Assignment-oop02-Practical
using oop_session03;

void separator()
{
    Console.WriteLine(new string('=', 55));
}


// 1. Create a DeliveryCenter
DeliveryCenter center = new DeliveryCenter();

// 2. Read the center name from the user
Console.Write("Enter Delivery Center Name: ");
center.CenterName = Console.ReadLine() ?? "Unknown";
Console.WriteLine();

// 3. Create one StandardShipment
Console.WriteLine("Enter Standard Shipment Data");
Console.Write("Tracking Code: ");
string code1 = Console.ReadLine() ?? "";
Console.Write("Description: ");
string desc1 = Console.ReadLine() ?? "";
Console.Write("Weight: ");
decimal weight1 = decimal.Parse(Console.ReadLine() ?? "0");
Console.Write("Delivery Fee: ");
decimal fee1 = decimal.Parse(Console.ReadLine() ?? "0");
Console.Write("City: ");
string city1 = Console.ReadLine() ?? "";
Console.Write("Street: ");
string street1 = Console.ReadLine() ?? "";
Console.Write("Building Number: ");
int building1 = int.Parse(Console.ReadLine() ?? "0");
DeliveryAddress addr1 = new DeliveryAddress(city1, street1, building1);
StandardShipment std1 = new StandardShipment(code1, desc1, weight1, fee1, addr1);

// 4. Create one ExpressShipment
Console.WriteLine("Enter Express Shipment Data");
Console.Write("Tracking Code: ");
string code2 = Console.ReadLine() ?? "";
Console.Write("Description: ");
string desc2 = Console.ReadLine() ?? "";
Console.Write("Weight: ");
decimal weight2 = decimal.Parse(Console.ReadLine() ?? "0");
Console.Write("Delivery Fee: ");
decimal fee2 = decimal.Parse(Console.ReadLine() ?? "0");
Console.Write("City: ");
string city2 = Console.ReadLine() ?? "";
Console.Write("Street: ");
string street2 = Console.ReadLine() ?? "";
Console.Write("Building Number: ");
int building2 = int.Parse(Console.ReadLine() ?? "0");
Console.Write("Extra Fee: ");
decimal extraFee = decimal.Parse(Console.ReadLine() ?? "0");
DeliveryAddress addr2 = new DeliveryAddress(city2, street2, building2);
ExpressShipment exp1 = new ExpressShipment(code2, desc2, weight2, fee2, addr2, extraFee);

// 5. Create one InternationalShipment
Console.WriteLine("Enter International Shipment Data");
Console.Write("Tracking Code: ");
string code3 = Console.ReadLine() ?? "";
Console.Write("Description: ");
string desc3 = Console.ReadLine() ?? "";
Console.Write("Weight: ");
decimal weight3 = decimal.Parse(Console.ReadLine() ?? "0");
Console.Write("Delivery Fee: ");
decimal fee3 = decimal.Parse(Console.ReadLine() ?? "0");
Console.Write("City: ");
string city3 = Console.ReadLine() ?? "";
Console.Write("Street: ");
string street3 = Console.ReadLine() ?? "";
Console.Write("Building Number: ");
int building3 = int.Parse(Console.ReadLine() ?? "0");
Console.Write("Destination Country: ");
string destCountry = Console.ReadLine() ?? "";
Console.Write("Customs Fee: ");
decimal customsFee = decimal.Parse(Console.ReadLine() ?? "0");
DeliveryAddress addr3 = new DeliveryAddress(city3, street3, building3);
InternationalShipment intl1 = new InternationalShipment(code3, desc3, weight3, fee3, addr3, destCountry, customsFee);

Console.WriteLine();

// 7. Add the shipments to the delivery center
center.AddShipment(std1);
center.AddShipment(exp1);
center.AddShipment(intl1);
Console.WriteLine("Shipment Added Successfully.");
Console.WriteLine("Shipment Added Successfully.");
Console.WriteLine("Shipment Added Successfully.");
Console.WriteLine();

// 8. Print all shipments
separator();
Console.WriteLine($"Delivery Center : {center.CenterName}");
separator();

Console.WriteLine("Standard Shipment\n");
std1.PrintShipment();
Console.WriteLine(new string('-', 55));

Console.WriteLine("\nExpress Shipment\n");
exp1.PrintShipment();
Console.WriteLine(new string('-', 55));

Console.WriteLine("\nInternational Shipment\n");
intl1.PrintShipment();
Console.WriteLine();

// 9. Search for a shipment using the existing tracking code indexer
Console.Write("Enter a tracking code to search: ");
string searchCode = Console.ReadLine() ?? "";
Shipment? found = center[searchCode];
if (found != null)
    Console.WriteLine($"Shipment found: {found.TrackingCode} - {found.Description}");
else
    Console.WriteLine("Shipment not found.");
Console.WriteLine();

// 10. Remove one shipment using its tracking code
Console.Write("Enter Tracking Code to Remove: ");
string removeCode = Console.ReadLine() ?? "";
if (center.RemoveShipment(removeCode))
    Console.WriteLine("Shipment Removed Successfully.");
else
    Console.WriteLine("Shipment not found.");
Console.WriteLine();

// 11. Print the remaining shipments
separator();
Console.WriteLine("Remaining Shipments");
separator();
center.PrintAllShipments();

#endregion

