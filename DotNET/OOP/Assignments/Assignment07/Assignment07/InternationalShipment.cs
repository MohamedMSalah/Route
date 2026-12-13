namespace Assignment07;

public class InternationalShipment : Shipment
{
    private string destinationCountry = "";
    private decimal customsFee;
    public string DestinationCountry
    {
        get => destinationCountry;
        set => destinationCountry = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Invalid country") : value;
    }
    public decimal CustomsFee
    {
        get => customsFee;
        set => customsFee = value >= 0 ? value : throw new ArgumentException("Invalid customs fee");
    }
    public override decimal EstimatedCost => base.EstimatedCost + CustomsFee;

    public InternationalShipment(string code, string description, decimal weight, decimal fee, DeliveryAddress destination, string country, decimal customsFee)
        : base(code, description, weight, fee, destination)
    {
        DestinationCountry = country;
        CustomsFee = customsFee;
    }

    public override void PrintShipment()
    {
        Console.WriteLine("International Shipment");
        base.PrintShipment();
    }

    protected override void PrintAdditionalDetails()
    {
        Console.WriteLine($"Destination Country : {DestinationCountry}");
        Console.WriteLine($"Customs Fee         : {CustomsFee:0.00} EGP");
    }

    public virtual void GenerateCustomsReport()
    {
        Console.WriteLine($"Customs Report: {TrackingCode} - {DestinationCountry} - {CustomsFee:0.00} EGP");
    }
}
