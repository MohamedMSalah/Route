namespace Assignment09;

public class DeliveryCenter
{
    public string CenterName { get; set; }
    public Driver? Driver { get; set; }
    private Shipment?[] Shipments = new Shipment?[20];
    private int count;

    public int Capacity => Shipments.Length;

    public DeliveryCenter(string name) => CenterName = name;

    #region Indexers
    public Shipment? this[int index] => index >= 0 && index < count ? Shipments[index] : null;

    public Shipment? this[string code]
    {
        get
        {
            for (int i = 0; i < count; i++)
                if (Shipments[i]!.TrackingCode == code)
                    return Shipments[i];
            return null;
        }
    }
    #endregion

    #region Methods
    public bool AddShipment(Shipment shipment)
    {
        if (count == Shipments.Length || this[shipment.TrackingCode] != null)
            return false;
        Shipments[count++] = shipment;
        return true;
    }

    public bool RemoveShipment(string code)
    {
        for (int i = 0; i < count; i++)
        {
            if (Shipments[i]!.TrackingCode == code)
            {
                for (int j = i; j < count - 1; j++)
                    Shipments[j] = Shipments[j + 1];
                Shipments[--count] = null;
                return true;
            }
        }
        return false;
    }

    public void PrintAllShipments()
    {
        DeliveryUtilities.PrintSystemTitle($"Delivery Center : {CenterName}");
        Console.WriteLine($"Driver : {Driver?.FullName ?? "Not assigned"}");
        foreach (Shipment? shipment in Shipments)
        {
            if (shipment is null) continue;
            DeliveryUtilities.PrintSeparator();
            shipment.PrintShipment();
        }
    }
    public void PrintTrackingStatuses()
    {
        foreach (Shipment? shipment in Shipments)
        {
            if (shipment is ITrackable trackable)
                DeliveryReport.PrintShipment(trackable);
        }
    }
    #endregion
}
