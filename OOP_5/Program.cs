using OOP_5;

Console.WriteLine("Elgazar..");

#region Theoretical Questions

//Q1 Object Copying
//a) Both variables hold the same reference, so they point to the same object in memory.
//b) No. No new object is created, only the reference is copied. A change through one variable is seen through the other.
//c) Copying an object creates a new, separate object. Copying a reference creates another pointer to the same object.

//Q2 Shallow Copy vs Deep Copy
//a) Shallow Copy: creates a new object and copies the field values as they are (value types copied, reference types copy only the reference).
//b) Deep Copy: creates a new object and also new copies of all the objects it references.
//c) They still point to the same objects as the original (shared).
//d) They are cloned, so the copy gets its own independent objects.
//e) Copying a shipment and changing its address: with Deep Copy the original shipment's address stays unchanged.

//Q3 Static Members
//a) A static field belongs to the class and is shared by all objects (one copy). An instance field belongs to each object separately.
//b) A static method belongs to the class and is called using the class name. No, it can't directly access instance members because it has no "this".
//c) It initializes static members. It has no access modifier or parameters, runs automatically once before the first object is created or any static member is accessed.
//d) A class that contains only static members. No, you can't create an object from it (and it can't be inherited).

//Q4 Extension Methods
//a) A method that adds functionality to an existing type without modifying it or inheriting from it.
//b) The "this" keyword.
//c) Inside a static class, as a static method.
//d) No, only public (and internal) members.

//Q5 Partial Classes and Partial Methods
//a) A class split across multiple files using the "partial" keyword; the compiler merges them into one class.
//b) To organize a big class by responsibility, let several developers work on it at the same time, and separate generated code from handwritten code.
//c) A method declared in one part of a partial class and (optionally) implemented in another part.
//d) The compiler removes the declaration and all calls to it, with no error.
#endregion

#region Practical

// ---------- Title ----------
DeliveryUtilities.PrintSystemTitle("Smart Delivery Management System");
Console.WriteLine();

// أول استدعاء لـ static member بيشغّل الـ static constructor تلقائي
Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}\n");

// ---------- Delivery Center ----------
DeliveryCenter center = new DeliveryCenter();
Console.Write("Enter the delivery center name: ");
center.CenterName = Console.ReadLine();

DeliveryUtilities.PrintSystemTitle("Creating Shipments...");

//☐ a. Create one StandardShipment.
Console.WriteLine("\n--- Standard Shipment ---");
Console.Write("Tracking Code (e.g. SH001): ");
string code1 = Console.ReadLine();
Console.Write("Description: ");
string desc1 = Console.ReadLine();

double weight1;
Console.Write("Weight (kg): ");
while (!double.TryParse(Console.ReadLine(), out weight1) || weight1 <= 0)
{
    Console.Write("Invalid weight. Enter a number greater than 0: ");
}

decimal fee1;
Console.Write("Delivery Fee (EGP): ");
while (!decimal.TryParse(Console.ReadLine(), out fee1) || fee1 <= 0)
{
    Console.Write("Invalid fee. Enter a number greater than 0: ");
}

Console.Write("City : ");
string city1 = Console.ReadLine();
Console.Write("Street: ");
string street1 = Console.ReadLine();

int building1;
Console.Write("Building Number: ");
while (!int.TryParse(Console.ReadLine(), out building1) || building1 <= 0)
{
    Console.Write("Invalid number. Enter a whole number greater than 0: ");
}

StandardShipment standard = new StandardShipment(code1, desc1, weight1, fee1,
    new DeliveryAddress(city1, street1, building1));
Console.WriteLine("Standard Shipment Created");

//☐ b. Create one ExpressShipment.
Console.WriteLine("\n--- Express Shipment ---");
Console.Write("Tracking Code (e.g. SH002): ");
string code2 = Console.ReadLine();
Console.Write("Description: ");
string desc2 = Console.ReadLine();

double weight2;
Console.Write("Weight (kg): ");
while (!double.TryParse(Console.ReadLine(), out weight2) || weight2 <= 0)
{
    Console.Write("Invalid weight. Enter a number greater than 0: ");
}

decimal fee2;
Console.Write("Delivery Fee (EGP): ");
while (!decimal.TryParse(Console.ReadLine(), out fee2) || fee2 <= 0)
{
    Console.Write("Invalid fee. Enter a number greater than 0: ");
}

Console.Write("City: ");
string city2 = Console.ReadLine();
Console.Write("Street: ");
string street2 = Console.ReadLine();

int building2;
Console.Write("Building Number: ");
while (!int.TryParse(Console.ReadLine(), out building2) || building2 <= 0)
{
    Console.Write("Invalid number. Enter a whole number greater than 0: ");
}

decimal extraFee;
Console.Write("Extra Fee (EGP): ");
while (!decimal.TryParse(Console.ReadLine(), out extraFee) || extraFee <= 0)
{
    Console.Write("Invalid extra fee. Enter a number greater than 0: ");
}

ExpressShipment express = new ExpressShipment(code2, desc2, weight2, fee2,
    new DeliveryAddress(city2, street2, building2), extraFee);
Console.WriteLine("Express Shipment Created");

//☐ c. Create one InternationalShipment.
Console.WriteLine("\n--- International Shipment ---");
Console.Write("Tracking Code (e.g. SH003): ");
string code3 = Console.ReadLine();
Console.Write("Description: ");
string desc3 = Console.ReadLine();

double weight3;
Console.Write("Weight (kg): ");
while (!double.TryParse(Console.ReadLine(), out weight3) || weight3 <= 0)
{
    Console.Write("Invalid weight. Enter a number greater than 0: ");
}

decimal fee3;
Console.Write("Delivery Fee (EGP): ");
while (!decimal.TryParse(Console.ReadLine(), out fee3) || fee3 <= 0)
{
    Console.Write("Invalid fee. Enter a number greater than 0: ");
}

Console.Write("City: ");
string city3 = Console.ReadLine();
Console.Write("Street: ");
string street3 = Console.ReadLine();

int building3;
Console.Write("Building Number: ");
while (!int.TryParse(Console.ReadLine(), out building3) || building3 <= 0)
{
    Console.Write("Invalid number. Enter a whole number greater than 0: ");
}

Console.Write("Destination Country: ");
string country = Console.ReadLine();

decimal customsFee;
Console.Write("Customs Fee (EGP): ");
while (!decimal.TryParse(Console.ReadLine(), out customsFee) || customsFee <= 0)
{
    Console.Write("Invalid customs fee. Enter a number greater than 0: ");
}

InternationalShipment international = new InternationalShipment(code3, desc3, weight3, fee3,
    new DeliveryAddress(city3, street3, building3), country, customsFee);
Console.WriteLine("International Shipment Created");

// ---------- Static counter ----------
Console.WriteLine($"\nTotal Shipments Created : {Shipment.GetTotalShipmentsCreated()}\n");

//☐ d. Add all shipments to the DeliveryCenter.
center.AddShipment(standard);
center.AddShipment(express);
center.AddShipment(international);

//☐ e. Print all shipment details.
DeliveryUtilities.PrintSystemTitle(center.CenterName);
Console.WriteLine();
center.PrintAllShipments();

//☐ f. Print the tracking status of every shipment.
DeliveryUtilities.PrintSystemTitle("Tracking Status");
Console.WriteLine();
center.PrintTrackingStatuses();
Console.WriteLine();

//☐ g. Print the insurance cost of every shipment.
DeliveryUtilities.PrintSystemTitle("Insurance");
Console.WriteLine();
DeliveryReport report = new DeliveryReport();
Console.Write("Standard Shipment ");
report.PrintInsurance(standard);
Console.Write("Express Shipment ");
report.PrintInsurance(express);
Console.Write("International Shipment ");
report.PrintInsurance(international);
Console.WriteLine();

//☐ h. Store the shipment objects in an ITrackable[] array and print their tracking statuses.
ITrackable[] trackables = { standard, express, international };
Console.WriteLine("------------------------------------------");
foreach (ITrackable t in trackables)
{
    report.PrintShipment(t);
}

//☐ i. Store the shipment objects in an IInsurable[] array and print their insurance values.
Console.WriteLine("------------------------------------------");
IInsurable[] insurables = { standard, express, international };
foreach (IInsurable i in insurables)
{
    Console.WriteLine($"{i.CalculateInsurance():F2} EGP");
}
Console.WriteLine();
Console.WriteLine("Interface Polymorphism Demonstrated Successfully.\n");

//------------------------- Assignment 05 -------------------------

// ---------- 1. Object Copying ----------
DeliveryUtilities.PrintSystemTitle("Object Copying");
Console.WriteLine();

Shipment shipment1 = standard;
Shipment shipment2 = shipment1;                 // reference assignment (no new object)
Shipment shipment3 = shipment1.CopyShipment();  // real copy (new object)

Console.WriteLine($"Original Shipment : {shipment1.TrackingCode}");
Console.WriteLine($"Assigned Shipment : {shipment2.TrackingCode}");
Console.WriteLine($"\nSame Object (assignment)   : {ReferenceEquals(shipment1, shipment2)}");  // True
Console.WriteLine($"Same Object (CopyShipment) : {ReferenceEquals(shipment1, shipment3)}\n"); // False

// ---------- 2. Shallow Copy ----------
string originalCity = standard.Destination.City;   // نحفظ المدينة الأصلية

Console.WriteLine("------------------------------------------");
Console.WriteLine("Shallow Copy");
Console.WriteLine("------------------------------------------\n");

Shipment shallow = standard.ShallowCopy();
Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");
Console.WriteLine($"Copied Shipment Address   : {shallow.Destination.City}");

Console.WriteLine("\nChanging copied shipment address...\n");
shallow.Destination.City = "Giza";

Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");   // Giza
Console.WriteLine($"Copied Shipment Address   : {shallow.Destination.City}");    // Giza
Console.WriteLine($"\nSame Shipment Object        : {ReferenceEquals(standard, shallow)}");                         // False
Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(standard.Destination, shallow.Destination)}\n"); // True

standard.Destination.City = originalCity;   // رجّع القيمة الأصلية

// ---------- 3. Deep Copy ----------
Console.WriteLine("------------------------------------------");
Console.WriteLine("Deep Copy");
Console.WriteLine("------------------------------------------\n");

Shipment deep = standard.DeepCopy();
Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");
Console.WriteLine($"Copied Shipment Address   : {deep.Destination.City}");

Console.WriteLine("\nChanging copied shipment address...\n");
deep.Destination.City = "Giza";

Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");   // Cairo
Console.WriteLine($"Copied Shipment Address   : {deep.Destination.City}");       // Giza
Console.WriteLine($"\nSame DeliveryAddress Object : {ReferenceEquals(standard.Destination, deep.Destination)}\n"); // False

// ---------- 4. Extension Methods ----------
DeliveryUtilities.PrintSystemTitle("Extension Methods");
Console.WriteLine();

standard.UpdateTrackingStatus("In Transit");
express.UpdateTrackingStatus("Out For Delivery");
international.UpdateTrackingStatus("Delivered");
Console.WriteLine();

Shipment[] shipments = { standard, express, international };
foreach (Shipment s in shipments)
{
    Console.WriteLine(s.GetSummary());
}
Console.WriteLine();
Console.WriteLine($"{standard.TrackingCode} Is Delivered : {standard.IsDelivered()}");
Console.WriteLine($"{international.TrackingCode} Is Delivered : {international.IsDelivered()}\n");

// ---------- 5. Tracking Status ----------
DeliveryUtilities.PrintSystemTitle("Tracking Status");
Console.WriteLine();
express.UpdateTrackingStatus("Out For Delivery");
Console.WriteLine();

// ---------- 6. Static Utilities ----------
DeliveryUtilities.PrintSystemTitle("Static Utilities");
Console.WriteLine();
Console.WriteLine("------------------------------------------");
Console.WriteLine("Delivery Center");
Console.WriteLine("------------------------------------------\n");
Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}\n");

// ---------- 7. Partial Method ----------
DeliveryUtilities.PrintSystemTitle("Partial Method");
Console.WriteLine();
international.UpdateTrackingStatus("Delivered");
Console.WriteLine();

DeliveryUtilities.PrintSystemTitle("Assignment Completed");

#endregion