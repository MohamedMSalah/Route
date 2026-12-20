namespace Assignment09;

public sealed class CompletedShipment : Shipment, IInsurable
{
    public CompletedShipment(string code, string description, decimal weight, decimal fee, DeliveryAddress destination)
        : base(code, description, weight, fee, destination, "Delivered") { }

    public override decimal EstimatedCost => BaseEstimatedCost;

    public override void PrintShipment()
    {
        Console.WriteLine("Completed Shipment");
        PrintCommonDetails();
    }

    public decimal CalculateInsurance() => EstimatedCost * 0.05m;
}
