using System.Globalization;

namespace Assignment09;

public static class ShipmentExtensions
{
    public static string GetSummary(this Shipment shipment)
    {
        string weight = shipment.Weight.ToString("0.##", CultureInfo.InvariantCulture);
        return $"{shipment.TrackingCode} | {shipment.ShipmentType} | {weight} KG | {shipment.GetTrackingStatus()}";
    }

    public static bool IsDelivered(this Shipment shipment)
    {
        return shipment.GetTrackingStatus() == "Delivered";
    }
}
