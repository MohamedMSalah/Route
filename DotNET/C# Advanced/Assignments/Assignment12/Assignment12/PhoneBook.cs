internal static class PhoneBook
{
    public static void Run()
    {
        Dictionary<string, string> contacts = new()
        {
            ["Ahmed"] = "01011111111", ["Sara"] = "01022222222",
            ["Ali"] = "01033333333", ["Mona"] = "01044444444"
        };
        contacts["Omar"] = "01055555555";
        contacts["Sara"] = "01099999999";
        Console.WriteLine("Added Omar and updated Sara using the indexer.");
        try { contacts.Add("Ahmed", "01000000000"); }
        catch (ArgumentException exception) { Console.WriteLine($"Add duplicate error: {exception.Message}"); }
        bool added = contacts.TryAdd("Ahmed", "01000000000");
        Console.WriteLine($"TryAdd duplicate Ahmed succeeded? {added}");
        const string searchedName = "Ali";
        if (contacts.TryGetValue(searchedName, out string? phoneNumber))
            Console.WriteLine($"{searchedName}: {phoneNumber}");
        else
            Console.WriteLine($"{searchedName}: Not Found");
        string missingContact = contacts.GetValueOrDefault("Hany", "Not Found");
        Console.WriteLine($"Hany: {missingContact}");
        Console.WriteLine($"Keys: {string.Join(", ", contacts.Keys)}");
        Console.WriteLine($"Values: {string.Join(", ", contacts.Values)}");
    }
}
