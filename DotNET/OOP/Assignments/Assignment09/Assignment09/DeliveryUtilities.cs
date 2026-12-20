namespace Assignment09;

public static class DeliveryUtilities
{
    public static void PrintSeparator()
    {
        Console.WriteLine("------------------------------------------");
    }

    public static void PrintSystemTitle()
    {
        PrintSystemTitle("Delivery Center");
    }

    public static void PrintSystemTitle(string title)
    {
        Console.WriteLine("==========================================");
        Console.WriteLine(title);
        Console.WriteLine("==========================================");
    }
}
