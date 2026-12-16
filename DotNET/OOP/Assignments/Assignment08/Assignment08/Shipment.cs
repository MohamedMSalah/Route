namespace Assignment08;

public abstract class Shipment
{
    #region Properties
    private string trackingCode = "";
    private string description = "";
    private decimal weight;
    private decimal deliveryFee;

    public string TrackingCode
    {
        get => trackingCode;
        set => trackingCode = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Invalid tracking code") : value;
    }
    public string Description
    {
        get => description;
        set => description = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Invalid description") : value;
    }
    public decimal Weight
    {
        get => weight;
        set => weight = value > 0 ? value : throw new ArgumentException("Invalid weight");
    }
    public decimal DeliveryFee
    {
        get => deliveryFee;
        private set => deliveryFee = value >= 0 ? value : throw new ArgumentException("Invalid fee");
    }

    // Composition: each shipment owns an address value.
    public DeliveryAddress Destination { get; set; }
    public DeliveryAddress Address => Destination;
    public abstract decimal EstimatedCost { get; }
    protected decimal BaseEstimatedCost => DeliveryFee + Weight * 5;
    #endregion

    #region Constructors
    protected Shipment(string code, string description, decimal weight, DeliveryAddress destination)
        : this(code, description, weight, 0, destination) { }

    protected Shipment(string code, string description, decimal weight, decimal fee, DeliveryAddress destination)
    {
        TrackingCode = code;
        Description = description;
        Weight = weight;
        DeliveryFee = fee;
        Destination = destination;
    }
    #endregion

    #region Methods
    public void UpdateDeliveryFee(decimal fee) => DeliveryFee = fee;

    // Method overloading (static binding).
    public void UpdateWeight(decimal weight) => Weight = weight;

    public void UpdateWeight(decimal weight, decimal packingWeight)
    {
        if (weight <= 0) throw new ArgumentException("Invalid weight");
        if (packingWeight < 0) throw new ArgumentException("Invalid packing weight");
        UpdateWeight(weight + packingWeight);
    }

    public abstract void PrintShipment();

    // Print details shared by all shipments.
    protected void PrintCommonDetails()
    {
        Console.WriteLine($"Tracking Code       : {TrackingCode}");
        Console.WriteLine($"Description         : {Description}");
        Console.WriteLine($"Weight              : {Weight:0.##} KG");
        Console.WriteLine($"Delivery Fee        : {DeliveryFee:0.##} EGP");
        Console.WriteLine($"Destination         : {Destination.City}, {Destination.Street}");
        PrintAdditionalDetails();
        Console.WriteLine($"Estimated Cost      : {EstimatedCost:0.##} EGP");
    }

    protected virtual void PrintAdditionalDetails() { }
    #endregion
}
