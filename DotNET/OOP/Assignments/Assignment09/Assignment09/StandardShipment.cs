namespace Assignment09;

public class StandardShipment : Shipment, IInsurable
{
    public StandardShipment(string code, string description, decimal weight, decimal fee, DeliveryAddress destination)
        : this(code, description, weight, fee, destination, "Ready") { }

    public StandardShipment(string code, string description, decimal weight, decimal fee,
        DeliveryAddress destination, string initialStatus)
        : base(code, description, weight, fee, destination, initialStatus) { }

    public override decimal EstimatedCost => BaseEstimatedCost;

    public override void PrintShipment()
    {
        Console.WriteLine("Standard Shipment");
        PrintCommonDetails();
    }

    public decimal CalculateInsurance() => EstimatedCost * 0.05m;
}
