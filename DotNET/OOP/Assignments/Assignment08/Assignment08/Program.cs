namespace Assignment08;

internal class Program
{
    static void Main()
    {
        #region Part 01 - Theoretical Questions
        // Q1 (a): Abstraction hides details
        // Q1 (b): It reduces complexity and makes code easier to maintain and extend.
        //  encapsulation, inheritance, and polymorphism.

        // Q2 (a): Abstract classes can share state and behavior but cannot be instantiated.
        // Interfaces define contracts without instance fields or constructors also have default implementations.
        // Q2 (b): Use an interface for shared capabilities.
        // Use an abstract class for shared state and behavior.
        // Q2 (c): A class has one direct base class but can implement multiple interfaces.
        #endregion

        RunInteractive();
    }

    static void RunInteractive()
    {
        DeliveryCenter center = new DeliveryCenter(ReadText("Delivery Center Name"));
        int driverId = ReadDriverId();
        center.Driver = new Driver(driverId, ReadText("Driver Name"), ReadText("Driver Phone Number"));
        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine(i == 0 ? "Standard Shipment" : i == 1 ? "Express Shipment" : "International Shipment");
            string code = ReadText("Tracking Code");
            if (center[code] != null)
            {
                Console.WriteLine("Tracking code already exists.");
                i--;
                continue;
            }
            string description = ReadText("Description");
            decimal weight = ReadNumber("Weight", true);
            decimal fee = ReadNumber("Delivery Fee");
            DeliveryAddress address = new DeliveryAddress(ReadText("City"), ReadText("Street"));
            Shipment shipment;
            if (i == 0)
                shipment = new StandardShipment(code, description, weight, fee, address);
            else if (i == 1)
                shipment = new ExpressShipment(code, description, weight, fee, address, ReadNumber("Extra Fee"));
            else
                shipment = new InternationalShipment(code, description, weight, fee, address, ReadText("Destination Country"), ReadNumber("Customs Fee"));

            if (center.AddShipment(shipment))
                Console.WriteLine("Shipment Added Successfully.");
        }
        center.PrintAllShipments();
        Console.WriteLine("\nTracking Status");
        center.PrintTrackingStatuses();
        Console.WriteLine("\nInsurance");
        for (int i = 0; i < 3; i++)
        {
            if (center[i] is IInsurable shipment)
                DeliveryReport.PrintInsurance(shipment);
        }
        Shipment? found = center[ReadText("Enter Tracking Code to Search")];
        if (found != null)
            found.PrintShipment();
        else
            Console.WriteLine("Shipment Not Found.");
        bool removed = center.RemoveShipment(ReadText("Enter Tracking Code to Remove"));
        Console.WriteLine(removed ? "Shipment Removed Successfully." : "Shipment Not Found.");
        Console.WriteLine("Remaining Shipments");
        center.PrintAllShipments();
    }

    static string ReadText(string message)
    {
        while (true)
        {
            Console.WriteLine(message + ":");
            string? value = Console.ReadLine();
            if (value == null) throw new InvalidOperationException("Input ended.");
            if (!string.IsNullOrWhiteSpace(value)) return value.Trim();
            Console.WriteLine("Invalid input.");
        }
    }

    static decimal ReadNumber(string message, bool positive = false)
    {
        while (true)
        {
            string value = ReadText(message);
            if (decimal.TryParse(value, out decimal number) && (positive ? number > 0 : number >= 0))
                return number;
            Console.WriteLine("Invalid number.");
        }
    }
    static int ReadDriverId()
    {
        while (true)
        {
            string value = ReadText("Driver ID");
            if (int.TryParse(value, out int id) && id > 0)
                return id;
            Console.WriteLine("Enter a positive whole number.");
        }
    }
}

