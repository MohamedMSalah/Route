namespace Assignment09;

public class ExpressShipment : Shipment, IInsurable
{
    private decimal extraFee;
    public decimal ExtraFee
    {
        get => extraFee;
        set => extraFee = value >= 0 ? value : throw new ArgumentException("Invalid extra fee");
    }
    public override decimal EstimatedCost => BaseEstimatedCost + ExtraFee;

    public ExpressShipment(string code, string description, decimal weight, decimal fee, DeliveryAddress destination, decimal extraFee)
        : this(code, description, weight, fee, destination, extraFee, "Out For Delivery") { }

    public ExpressShipment(string code, string description, decimal weight, decimal fee,
        DeliveryAddress destination, decimal extraFee, string initialStatus)
        : base(code, description, weight, fee, destination, initialStatus)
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

    public decimal CalculateInsurance() => EstimatedCost * 0.08m;
}
