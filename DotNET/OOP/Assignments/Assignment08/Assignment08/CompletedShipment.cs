namespace Assignment08;

// A sealed class cannot be inherited.
public sealed class CompletedShipment : Shipment, ITrackable, IInsurable
{
    public CompletedShipment(string code, string description, decimal weight, decimal fee, DeliveryAddress destination)
        : base(code, description, weight, fee, destination) { }

    public override decimal EstimatedCost => BaseEstimatedCost;

    public override void PrintShipment()
    {
        Console.WriteLine("Completed Shipment");
        PrintCommonDetails();
    }

    public string GetTrackingStatus() => $"Shipment {TrackingCode} has been Delivered.";

    // Use the standard insurance rate.
    public decimal CalculateInsurance() => EstimatedCost * 0.05m;
}
