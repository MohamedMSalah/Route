namespace Assignment09;

public static class DeliveryHelper
{
    public static void PrintShipmentDetails(Shipment shipment)
    {
        if (shipment is not null)
            shipment.PrintShipment();
    }
}
