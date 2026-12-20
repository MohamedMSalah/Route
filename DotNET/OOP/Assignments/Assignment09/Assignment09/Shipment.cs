namespace Assignment09;

public abstract partial class Shipment : ITrackable
{
    #region Properties
    private string trackingCode = "";
    private string description = "";
    private decimal weight;
    private decimal deliveryFee;
    private DeliveryAddress destination = null!;
    private static int TotalShipmentsCreated;

    public string TrackingCode
    {
        get => trackingCode;
        private set => trackingCode = string.IsNullOrWhiteSpace(value)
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

    public DeliveryAddress Destination
    {
        get => destination;
        set => destination = value ?? throw new ArgumentNullException(nameof(value));
    }
    public DeliveryAddress Address => Destination;
    public virtual string ShipmentType => GetType().Name.Replace("Shipment", "");
    public abstract decimal EstimatedCost { get; }
    protected decimal BaseEstimatedCost => DeliveryFee + Weight * 5;
    #endregion

    #region Constructors
    static Shipment()
    {
        TotalShipmentsCreated = 0;
        Console.WriteLine("Shipment System Initialized");
    }

    protected Shipment(string code, string description, decimal weight, DeliveryAddress destination)
        : this(code, description, weight, 0, destination) { }

    protected Shipment(string code, string description, decimal weight, decimal fee, DeliveryAddress destination)
        : this(code, description, weight, fee, destination, "Ready") { }

    protected Shipment(string code, string description, decimal weight, decimal fee,
        DeliveryAddress destination, string initialStatus)
    {
        TrackingCode = code;
        Description = description;
        Weight = weight;
        DeliveryFee = fee;
        Destination = destination;
        InitializeTrackingStatus(initialStatus);
        TotalShipmentsCreated++;
    }
    #endregion

    #region Methods
    public Shipment CopyShipment() => DeepCopy();

    public Shipment ShallowCopy()
    {
        Shipment copy = (Shipment)MemberwiseClone();
        TotalShipmentsCreated++;
        return copy;
    }

    public Shipment DeepCopy()
    {
        Shipment copy = ShallowCopy();
        copy.Destination = new DeliveryAddress(Destination);
        return copy;
    }

    public static int GetTotalShipmentsCreated() => TotalShipmentsCreated;

    public void UpdateDeliveryFee(decimal fee) => DeliveryFee = fee;

    public void UpdateWeight(decimal weight) => Weight = weight;

    public void UpdateWeight(decimal weight, decimal packingWeight)
    {
        if (weight <= 0) throw new ArgumentException("Invalid weight");
        if (packingWeight < 0) throw new ArgumentException("Invalid packing weight");
        UpdateWeight(weight + packingWeight);
    }

    public abstract void PrintShipment();

    protected void PrintCommonDetails()
    {
        Console.WriteLine($"Tracking Code       : {TrackingCode}");
        Console.WriteLine($"Description         : {Description}");
        Console.WriteLine($"Weight              : {Weight:0.##} KG");
        Console.WriteLine($"Delivery Fee        : {DeliveryFee:0.##} EGP");
        Console.WriteLine($"Destination         : {Destination.City}, {Destination.Street}");
        Console.WriteLine($"Building Number     : {(Destination.BuildingNumber == 0 ? "Not specified" : Destination.BuildingNumber.ToString())}");
        PrintAdditionalDetails();
        Console.WriteLine($"Estimated Cost      : {EstimatedCost:0.##} EGP");
    }

    protected virtual void PrintAdditionalDetails() { }

    partial void OnTrackingStatusChanged(string newStatus)
    {
        Console.WriteLine($"Tracking status changed to: {newStatus}");
    }
    #endregion
}
