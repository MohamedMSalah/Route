namespace Assignment09;

public class InternationalShipment : Shipment, IInsurable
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
    public override decimal EstimatedCost => BaseEstimatedCost + CustomsFee;

    public InternationalShipment(string code, string description, decimal weight, decimal fee, DeliveryAddress destination, string country, decimal customsFee)
        : this(code, description, weight, fee, destination, country, customsFee, "Delivered") { }

    public InternationalShipment(string code, string description, decimal weight, decimal fee,
        DeliveryAddress destination, string country, decimal customsFee, string initialStatus)
        : base(code, description, weight, fee, destination, initialStatus)
    {
        DestinationCountry = country;
        CustomsFee = customsFee;
    }

    public override void PrintShipment()
    {
        Console.WriteLine("International Shipment");
        PrintCommonDetails();
    }

    protected override void PrintAdditionalDetails()
    {
        Console.WriteLine($"Destination Country : {DestinationCountry}");
        Console.WriteLine($"Customs Fee         : {CustomsFee:0.##} EGP");
    }

    public virtual void GenerateCustomsReport()
    {
        Console.WriteLine($"Customs Report: {TrackingCode} - {DestinationCountry} - {CustomsFee:0.##} EGP");
    }

    public decimal CalculateInsurance() => EstimatedCost * 0.12m;
}
