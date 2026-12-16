using System.Globalization;
using System.Text.RegularExpressions;

namespace Assignment08;

public static class DeliveryReport
{
    public static void PrintShipment(ITrackable shipment)
    {
        Console.WriteLine(shipment.GetTrackingStatus());
    }

    public static void PrintInsurance(IInsurable shipment)
    {
        // Format the type name for display.
        string name = Regex.Replace(shipment.GetType().Name, "(?<!^)([A-Z])", " $1");
        string cost = shipment.CalculateInsurance().ToString("F2", CultureInfo.InvariantCulture);
        Console.WriteLine($"{name} Insurance : {cost} EGP");
    }
}
