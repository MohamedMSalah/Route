namespace Assignment09;

internal class Program
{
    // Q1: Assignment shares the same object. Copying creates a new object.
    // Q2: A shallow copy shares the address. A deep copy lets you edit the address separately.
    // Q3: Static members belong to the class, instance members belong to objects, and the static constructor runs once before first use.
    // Q4: An extension method uses this on its first parameter in a static class and has no private access.
    // Q5: Partial classes split code across files. Calls to optional partial methods are removed if they have no implementation.

    static void Main()
    {
        DeliveryUtilities.PrintSystemTitle("Smart Delivery Management System");
        DeliveryCenter center = new DeliveryCenter("Main Branch");
        center.Driver = new Driver(1, "Ahmed", "01");

        Console.WriteLine($"Initial shipments created: {Shipment.GetTotalShipmentsCreated()}");
        try
        {
            EnterOrders(center);
        }
        catch (EndOfStreamException)
        {
            Console.WriteLine("Input ended.");
        }

        if (center[0] is not Shipment firstOrder)
        {
            Console.WriteLine("No orders entered.");
            return;
        }

        Console.WriteLine($"Total shipments created: {Shipment.GetTotalShipmentsCreated()}");
        ShowCopies(firstOrder);
        PrintEstimate(center);
    }

    static void EnterOrders(DeliveryCenter center)
    {
        for (int i = 0; i < center.Capacity; i++)
        {
            Console.WriteLine("1. Standard  2. Express  3. International  0. Finish");
            int type = ReadWholeNumber("Shipment type", 0, 3);
            if (type == 0)
                return;

            Shipment shipment = ReadOrder($"SH{i + 1:000}", type);
            center.AddShipment(shipment);
            Console.WriteLine($"Order {shipment.TrackingCode} added.");
        }

        Console.WriteLine("Delivery center is full.");
    }

    static Shipment ReadOrder(string code, int type)
    {
        string description = ReadText("Order description");
        decimal weight = ReadAmount("Weight (kg)", positive: true);
        decimal fee = ReadAmount("Delivery fee (EGP)");
        DeliveryAddress address = new DeliveryAddress(
            ReadText("City"),
            ReadText("Street"),
            ReadWholeNumber("Building number (0 if unknown)", 0, int.MaxValue));

        return type switch
        {
            1 => new StandardShipment(code, description, weight, fee, address),
            2 => new ExpressShipment(code, description, weight, fee, address,
                ReadAmount("Extra fee (EGP)"), "Ready"),
            _ => new InternationalShipment(code, description, weight, fee, address,
                ReadText("Destination country"), ReadAmount("Customs fee (EGP)"), "Ready")
        };
    }

    static void ShowCopies(Shipment original)
    {
        DeliveryUtilities.PrintSystemTitle("Object Copying");
        int before = Shipment.GetTotalShipmentsCreated();
        Shipment assigned = original;
        Console.WriteLine($"Assignment shares the shipment: {ReferenceEquals(original, assigned)}");
        Console.WriteLine($"Shipment count after assignment: {before} -> {Shipment.GetTotalShipmentsCreated()}");

        Shipment copy = original.CopyShipment();
        Console.WriteLine($"CopyShipment shares the shipment: {ReferenceEquals(original, copy)}");

        string originalCity = original.Address.City;
        string newCity = originalCity == "Giza" ? "Cairo" : "Giza";

        DeliveryUtilities.PrintSystemTitle("Shallow Copy");
        Shipment shallowCopy = original.ShallowCopy();
        PrintCopyDetails(original, shallowCopy, newCity);
        original.Address.City = originalCity;

        DeliveryUtilities.PrintSystemTitle("Deep Copy");
        Shipment deepCopy = original.DeepCopy();
        PrintCopyDetails(original, deepCopy, newCity);
        Console.WriteLine($"Total shipments created, including copies: {Shipment.GetTotalShipmentsCreated()}");

        DeliveryUtilities.PrintSystemTitle("Tracking Demo");
        Console.WriteLine(copy.GetSummary());
        Console.WriteLine($"Delivered: {copy.IsDelivered()}");
        copy.UpdateTrackingStatus("Delivered");
        Console.WriteLine($"Delivered: {copy.IsDelivered()}");
    }

    static void PrintCopyDetails(Shipment original, Shipment copy, string newCity)
    {
        Console.WriteLine($"Same shipment object: {ReferenceEquals(original, copy)}");
        Console.WriteLine($"Same address object: {ReferenceEquals(original.Address, copy.Address)}");
        Console.WriteLine($"Before: original city = {original.Address.City}, copied city = {copy.Address.City}");
        copy.Address.City = newCity;
        Console.WriteLine($"After: original city = {original.Address.City}, copied city = {copy.Address.City}");
    }

    static void PrintEstimate(DeliveryCenter center)
    {
        DeliveryUtilities.PrintSystemTitle("Order Estimates");
        Console.WriteLine("Estimated cost = delivery fee + weight x 5 EGP/kg + any extra or customs fee.");
        center.PrintAllShipments();

        decimal total = 0;
        for (int i = 0; center[i] is Shipment shipment; i++)
        {
            total += shipment.EstimatedCost;
            if (shipment is IInsurable insured)
                DeliveryReport.PrintInsurance(insured);
            if (shipment is InternationalShipment international)
                international.GenerateCustomsReport();
        }

        Console.WriteLine($"Total estimated delivery cost (before insurance): {total:0.00} EGP");
    }

    static string ReadText(string prompt)
    {
        while (true)
        {
            Console.WriteLine($"{prompt}:");
            string? value = Console.ReadLine();
            if (value == null)
                throw new EndOfStreamException();
            if (!string.IsNullOrWhiteSpace(value))
                return value.Trim();

            Console.WriteLine("Enter a value.");
        }
    }

    static decimal ReadAmount(string prompt, bool positive = false)
    {
        while (true)
        {
            if (decimal.TryParse(ReadText(prompt), out decimal amount) &&
                (positive ? amount > 0 : amount >= 0))
                return amount;

            Console.WriteLine(positive ? "Enter a number greater than zero." : "Enter zero or a positive number.");
        }
    }

    static int ReadWholeNumber(string prompt, int minimum, int maximum)
    {
        while (true)
        {
            if (int.TryParse(ReadText(prompt), out int number) && number >= minimum && number <= maximum)
                return number;

            Console.WriteLine("Enter a valid whole number.");
        }
    }
}
