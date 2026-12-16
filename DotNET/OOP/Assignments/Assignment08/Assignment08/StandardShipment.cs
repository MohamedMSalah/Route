namespace Assignment08;

public class StandardShipment : Shipment, ITrackable, IInsurable
{
    public StandardShipment(string code, string description, decimal weight, decimal fee, DeliveryAddress destination)
        : base(code, description, weight, fee, destination) { }

    public override decimal EstimatedCost => BaseEstimatedCost;

    public override void PrintShipment()
    {
        Console.WriteLine("Standard Shipment");
        PrintCommonDetails();
    }

    public string GetTrackingStatus() => $"Shipment {TrackingCode} is Ready.";

    public decimal CalculateInsurance() => EstimatedCost * 0.05m;
}
