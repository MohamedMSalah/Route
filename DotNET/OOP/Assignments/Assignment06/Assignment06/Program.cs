namespace Assignment06;

internal class Program
{
    static void Main()
    {
        #region Part 01
        // Q1-A: Class is a reference type. Struct is a value type.
        // Class support class inheritance # structs do not
        // Q1-B: Classes support shared references, inheritance and polymorphism.
        // Q2-A: Shipment.
        // Q2-B: ExpressShipment.
        // Q2-C: TrackingCode.
        // Q2-D: Inheritance reduces duplication and simplifies maintenance.
        #endregion

        #region Part 02
        DeliveryCenter center = new DeliveryCenter(ReadText("Enter Delivery Center Name"));
        for (int i = 0; i < 3; i++) // 3 times
        {
            Console.WriteLine(i == 0 ? "Standard Shipment" : i == 1 ?"Express Shipment" : "International Shipment");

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

        Shipment? found = center[ReadText("Enter Tracking Code to Search")];
        if (found != null)
            found.PrintShipment();
        else
            Console.WriteLine("Shipment Not Found.");

        bool removed = center.RemoveShipment(ReadText("Enter Tracking Code to Remove"));
        Console.WriteLine(removed ? "Shipment Removed Successfully." : "Shipment Not Found.");
        Console.WriteLine("Remaining Shipments");
        center.PrintAllShipments();
        #endregion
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
}
