namespace Assignment06;

public class Shipment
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
    public DeliveryAddress Destination { get; set; }
    public virtual decimal EstimatedCost => DeliveryFee + Weight * 5;
    #endregion

    #region Constructors
    public Shipment(string code, string description, decimal weight, DeliveryAddress destination)
        : this(code, description, weight, 0, destination) { }

    public Shipment(string code, string description, decimal weight, decimal fee, DeliveryAddress destination)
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

    public virtual void PrintShipment()
    {
        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Description : {Description}");
        Console.WriteLine($"Weight : {Weight} KG");
        Console.WriteLine($"Delivery Fee : {DeliveryFee} EGP");
        Console.WriteLine($"Destination : {Destination.City}, {Destination.Street}");
        Console.WriteLine($"Estimated Cost : {EstimatedCost} EGP");
    }
    #endregion
}
