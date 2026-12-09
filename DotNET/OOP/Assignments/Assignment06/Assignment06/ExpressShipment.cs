namespace Assignment06;

public class ExpressShipment : Shipment
{
    private decimal extraFee;
    public decimal ExtraFee
    {
        get => extraFee;
        set => extraFee = value >= 0 ? value : throw new ArgumentException("Invalid extra fee");
    }
    public override decimal EstimatedCost => base.EstimatedCost + ExtraFee;

    public ExpressShipment(string code, string description, decimal weight, decimal fee, DeliveryAddress destination, decimal extraFee)
        : base(code, description, weight, fee, destination)
    {
        ExtraFee = extraFee;
    }

    public override void PrintShipment()
    {
        Console.WriteLine("Express Shipment");
        Console.WriteLine($"Extra Fee : {ExtraFee} EGP");
        base.PrintShipment();
    }
}
