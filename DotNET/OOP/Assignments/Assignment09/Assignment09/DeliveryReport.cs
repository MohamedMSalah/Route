using System.Globalization;
using System.Text.RegularExpressions;

namespace Assignment09;

public static class DeliveryReport
{
    public static void PrintShipment(ITrackable shipment)
    {
        string status = shipment.GetTrackingStatus();
        if (shipment is Shipment delivery)
        {
            string message = status == "Delivered"
                ? $"Shipment {delivery.TrackingCode} has been Delivered."
                : $"Shipment {delivery.TrackingCode} is {status}.";
            Console.WriteLine(message);
        }
        else
            Console.WriteLine(status);
    }

    public static void PrintInsurance(IInsurable shipment)
    {
        string name = Regex.Replace(shipment.GetType().Name, "(?<!^)([A-Z])", " $1");
        string cost = shipment.CalculateInsurance().ToString("F2", CultureInfo.InvariantCulture);
        Console.WriteLine($"{name} Insurance : {cost} EGP");
    }
}
