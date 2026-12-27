using System.Globalization;

namespace Assignment11;

internal class Program
{
    static void Main()
    {
        List<Product> catalog = new()
        {
            new Product { Id=1, Name="Laptop", Category="Electronics", Price=1200, Stock=10 },
            new Product { Id=2, Name="Phone", Category="Electronics", Price=800, Stock=25 },
            new Product { Id=3, Name="T-Shirt", Category="Clothing", Price=30, Stock=100 },
            new Product { Id=4, Name="Jeans", Category="Clothing", Price=60, Stock=50 },
            new Product { Id=5, Name="Chocolate", Category="Food", Price=5, Stock=200 },
            new Product { Id=6, Name="Coffee Beans", Category="Food", Price=15, Stock=80 },
            new Product { Id=7, Name="C# Book", Category="Books", Price=45, Stock=30 },
            new Product { Id=8, Name="Novel", Category="Books", Price=20, Stock=60 },
            new Product { Id=9, Name="Headphones", Category="Electronics", Price=150, Stock=40 },
            new Product { Id=10, Name="Jacket", Category="Clothing", Price=120, Stock=15 }
        };

        string category = ReadString("Enter category to search: ");
        double maxPrice = ReadDouble("Enter max price: ", min: 0);
        int minStock = ReadInt("Enter minimum stock (0 for in stock): ", min: 0);
        string combinedCategory = ReadString("Enter category for combined search: ");
        double combinedMaxPrice = ReadDouble("Enter max price for combined search: ", min: 0);
        double expensivePrice = ReadDouble("Enter price threshold for Expensive label: ", min: 0);
        int lowStockLimit = ReadInt("Enter low-stock threshold: ", min: 0);

        try
        {
            if (!Console.IsOutputRedirected)
                Console.Clear();
            else
                Console.WriteLine();
        }
        catch
        {
            Console.WriteLine();
        }

        // Task 01
        PrintSearch(category, SearchProducts(catalog, p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase)));
        PrintSearch($"Under ${maxPrice}", SearchProducts(catalog, p => p.Price < maxPrice));
        string stockTitle = minStock == 0 ? "In Stock" : $"Stock > {minStock}";
        PrintSearch(stockTitle, SearchProducts(catalog, p => p.Stock > minStock));
        PrintSearch(
            $"{combinedCategory} Under ${combinedMaxPrice}",
            SearchProducts(catalog, p => p.Category.Equals(combinedCategory, StringComparison.OrdinalIgnoreCase) && p.Price < combinedMaxPrice));

        // 3.1
        Console.WriteLine("--- Short Report ---");
        PrintReport(catalog, p => Console.WriteLine($"{p.Name} - ${p.Price}"));
        Console.WriteLine("\n--- Detailed Report ---");
        PrintReport(catalog, p => Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));

        // 3.2
        Console.WriteLine("\n--- Summary List ---");
        List<string> summaries = TransformProducts(catalog, p => $"{p.Name} (${p.Price})");
        foreach (string summary in summaries)
            Console.WriteLine(summary);

        Console.WriteLine("\n--- Price Labels ---");
        List<string> labels = TransformProducts(catalog, p => p.Price > expensivePrice ? "Expensive!" : "Affordable");
        for (int i = 0; i < catalog.Count; i++)
            Console.WriteLine($"{catalog[i].Name}: {labels[i]}");

        // 3.3
        Console.WriteLine("\n--- Low-Stock Alert ---");
        List<Product> lowStock = FilterProducts(catalog, p => p.Stock < lowStockLimit);
        if (lowStock.Count == 0)
            Console.WriteLine("No products found.");
        else
            foreach (Product p in lowStock)
                Console.WriteLine($"[LOW STOCK] {p.Name}: only {p.Stock} left!");
    }

    // Task 01 - Func<Product, bool> takes a product and returns true or false to filter it.
    static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
    {
        List<Product> result = new();
        foreach (Product p in products)
            if (filter(p))
                result.Add(p);
        return result;
    }

    static void PrintSearch(string title, List<Product> products)
    {
        Console.WriteLine($"--- {title} ---");
        if (products.Count == 0)
            Console.WriteLine("No products found.");
        else
            foreach (Product p in products)
                Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");
        Console.WriteLine();
    }

    // 3.1 - Action<Product> runs an action on each product and returns nothing.
    static void PrintReport(List<Product> products, Action<Product> action)
    {
        foreach (Product p in products)
            action(p);
    }

    // 3.2 - Func<Product, string> takes a product and returns a formatted string.
    static List<string> TransformProducts(List<Product> products, Func<Product, string> transform)
    {
        List<string> result = new();
        foreach (Product p in products)
            result.Add(transform(p));
        return result;
    }

    // 3.3 - Predicate<Product> checks if a product matches a condition.
    static List<Product> FilterProducts(List<Product> products, Predicate<Product> predicate)
    {
        List<Product> result = new();
        foreach (Product p in products)
            if (predicate(p))
                result.Add(p);
        return result;
    }

    static string ReadString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (input is null)
                return string.Empty;
            if (!string.IsNullOrWhiteSpace(input))
                return input.Trim();
            Console.WriteLine("Value cannot be empty, try again.");
        }
    }

    static int ReadInt(string prompt, int min = int.MinValue)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (input is null)
                return min;
            if (int.TryParse(input, out int value) && value >= min)
                return value;
            Console.WriteLine("Invalid number, try again.");
        }
    }

    static double ReadDouble(string prompt, double min = double.MinValue)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (input is null)
                return min;
            if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double value) && value >= min)
                return value;
            Console.WriteLine("Invalid number, try again.");
        }
    }
}
