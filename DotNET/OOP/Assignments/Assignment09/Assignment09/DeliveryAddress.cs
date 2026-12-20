namespace Assignment09;

public class DeliveryAddress
{
    private string city = "";
    private string street = "";
    private int buildingNumber;

    public string City
    {
        get => city;
        set => city = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Invalid city") : value;
    }

    public string Street
    {
        get => street;
        set => street = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Invalid street") : value;
    }

    public int BuildingNumber
    {
        get => buildingNumber;
        set => buildingNumber = value >= 0
            ? value : throw new ArgumentException("Invalid building number");
    }

    public DeliveryAddress(string city, string street)
        : this(city, street, 0) { }

    public DeliveryAddress(string city, string street, int buildingNumber)
    {
        City = city;
        Street = street;
        BuildingNumber = buildingNumber;
    }

    public DeliveryAddress(DeliveryAddress address)
        : this(address.City, address.Street, address.BuildingNumber) { }
}
