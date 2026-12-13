namespace Assignment07;

public class PriorityInternationalShipment : InternationalShipment
{
    public PriorityInternationalShipment(string code, string description, decimal weight, decimal fee, DeliveryAddress destination, string country, decimal customsFee)
        : base(code, description, weight, fee, destination, country, customsFee) { }

    public override void PrintShipment()
    {
        Console.WriteLine("Priority Shipment");
        base.PrintShipment();
    }

    //  cannot override the method
    public sealed override void GenerateCustomsReport()
    {
        Console.WriteLine("Priority Customs Report");
        base.GenerateCustomsReport();
    }
}
