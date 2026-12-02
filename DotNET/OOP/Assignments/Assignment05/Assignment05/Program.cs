namespace Assignment05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            // Q1-A: Struct is a value type. Changing the copy does not change the original.
            // Q1-B: Class is a reference type. Both variables refer to the same object.
            #endregion

            #region Q2
            // Q2-A: Public fields have no validation, allow invalid values,
            // and can be changed directly from outside the struct.
            // Q2-B: Private fields and public properties protect and validate data.
            #endregion

            #region Q6
            // Q6-A
            DeliveryCenter center = new DeliveryCenter();

            // Q6-B, Q6-C
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"Enter Shipment {i + 1} Data");

                string trackingCode;
                do
                {
                    Console.Write("Tracking Code: ");
                    trackingCode = Console.ReadLine() ?? "";
                } while (string.IsNullOrWhiteSpace(trackingCode));

                Console.Write("Description: ");
                string description = Console.ReadLine() ?? "";

                double weight;
                do
                {
                    Console.Write("Weight: ");
                } while (!double.TryParse(Console.ReadLine(), out weight) ||
                         !(weight > 0) || double.IsInfinity(weight));

                decimal fee;
                do
                {
                    Console.Write("Delivery Fee: ");
                } while (!decimal.TryParse(Console.ReadLine(), out fee) || fee <= 0);

                Console.Write("City: ");
                string city = Console.ReadLine() ?? "";

                Console.Write("Street: ");
                string street = Console.ReadLine() ?? "";

                int number;
                do
                {
                    Console.Write("Building Number: ");
                } while (!int.TryParse(Console.ReadLine(), out number));

                DeliveryAddress address = new DeliveryAddress(city, street, number);
                Shipment shipment = new Shipment(trackingCode, description, weight, fee, address);

                if (center.AddShipment(shipment))
                    Console.WriteLine("Shipment added successfully.");
                else
                    Console.WriteLine("Shipment could not be added.");

                Console.WriteLine();
            }

            // Q6-D
            Console.WriteLine("--- All Shipments ---");
            for (int i = 0; i < 3; i++)
                center.GetShipment(i).PrintShipment();

            // Q6-E, Q6-F, Q6-G
            Console.Write("Enter a tracking code to search: ");
            string code = Console.ReadLine() ?? "";
            Shipment result = center.FindShipment(code);

            if (string.IsNullOrEmpty(result.TrackingCode))
                Console.WriteLine("Shipment not found.");
            else
                result.PrintShipment();

            // Q6-H
            Console.WriteLine("--- Struct Copy Test ---");
            DeliveryAddress original = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            DeliveryAddress copy = original;
            copy.Street = "Makram Ebeid Street";
            copy.BuildingNumber = 20;

            Console.WriteLine($"Original Address: {original.GetFullAddress()}");
            Console.WriteLine($"Copied Address: {copy.GetFullAddress()}");
            #endregion
        }
    }
}
