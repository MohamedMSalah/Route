namespace Assignment08;

public class ExpressShipment : Shipment, ITrackable, IInsurable
{
    private decimal extraFee;
    public decimal ExtraFee
    {
        get => extraFee;
        set => extraFee = value >= 0 ? value : throw new ArgumentException("Invalid extra fee");
    }
    public override decimal EstimatedCost => BaseEstimatedCost + ExtraFee;

    public ExpressShipment(string code, string description, decimal weight, decimal fee, DeliveryAddress destination, decimal extraFee)
        : base(code, description, weight, fee, destination)
    {
        ExtraFee = extraFee;
    }

    public override void PrintShipment()
    {
        Console.WriteLine("Express Shipment");
        PrintCommonDetails();
    }

    protected override void PrintAdditionalDetails()
    {
        Console.WriteLine($"Extra Fee           : {ExtraFee:0.##} EGP");
    }

    public string GetTrackingStatus() => $"Shipment {TrackingCode} is Out for Delivery.";

    public decimal CalculateInsurance() => EstimatedCost * 0.08m;
}
