internal static class Leaderboard
{
    public static void Run()
    {
        SortedList<int, string> leaderboard = new()
        {
            [500] = "Ahmed", [200] = "Sara", [800] = "Ali", [350] = "Mona"
        };
        PrintLeaderboard(leaderboard);
        Console.WriteLine($"First key: {leaderboard.Keys[0]}");
        Console.WriteLine($"First value: {leaderboard.Values[0]}");
        Console.WriteLine($"Does score 500 exist? {leaderboard.ContainsKey(500)}");
        if (leaderboard.TryGetValue(999, out string? player))
            Console.WriteLine($"Player with score 999: {player}");
        else
            Console.WriteLine("No player found with score 999.");
        bool removed = leaderboard.Remove(200);
        Console.WriteLine($"Removed score 200? {removed}");
        Console.WriteLine("Updated leaderboard:");
        PrintLeaderboard(leaderboard);
    }

    private static void PrintLeaderboard(SortedList<int, string> leaderboard)
    {
        Console.WriteLine("Leaderboard (ascending by score):");
        foreach (KeyValuePair<int, string> entry in leaderboard)
            Console.WriteLine($"{entry.Key} = {entry.Value}");
    }
}
