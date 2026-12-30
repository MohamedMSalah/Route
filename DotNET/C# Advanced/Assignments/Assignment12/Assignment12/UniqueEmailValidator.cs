internal static class UniqueEmailValidator
{
    public static void Run()
    {
        HashSet<string> emails = new(StringComparer.OrdinalIgnoreCase)
        {
            "ahmed@test.com", "AHMED@test.com", "sara@test.com", "Sara@Test.Com"
        };
        Console.WriteLine($"Stored emails: {string.Join(", ", emails)}");
        Console.WriteLine($"Count: {emails.Count}");
        Console.WriteLine("Only two emails are stored because the comparer ignores letter casing.");
        HashSet<int> setA = [1, 2, 3, 4, 5];
        HashSet<int> setB = [4, 5, 6, 7, 8];
        HashSet<int> union = new(setA); union.UnionWith(setB);
        Console.WriteLine($"Union: {FormatSet(union)}");
        HashSet<int> intersection = new(setA); intersection.IntersectWith(setB);
        Console.WriteLine($"Intersection: {FormatSet(intersection)}");
        HashSet<int> difference = new(setA); difference.ExceptWith(setB);
        Console.WriteLine($"A Except B: {FormatSet(difference)}");
        HashSet<int> subset = [1, 2];
        Console.WriteLine($"Is {{1, 2}} a subset of A? {subset.IsSubsetOf(setA)}");
    }

    private static string FormatSet(IEnumerable<int> values) =>
        $"{{{string.Join(", ", values.Order())}}}";
}
