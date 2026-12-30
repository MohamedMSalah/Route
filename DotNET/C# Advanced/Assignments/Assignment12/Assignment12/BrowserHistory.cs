internal static class BrowserHistory
{
    public static void Run()
    {
        Stack<string> history = new();
        string[] pages = ["google.com", "github.com", "stackoverflow.com", "youtube.com", "claude.ai"];
        foreach (string page in pages) history.Push(page);
        Console.WriteLine($"History (top first): {string.Join(" -> ", history)}");
        if (history.TryPeek(out string? currentPage))
            Console.WriteLine($"Current page (Peek): {currentPage}");
        for (int i = 0; i < 3; i++)
            if (history.TryPop(out string? pageLeft)) Console.WriteLine($"Back: leaving {pageLeft}");
        Console.WriteLine($"Current page after going back: {history.Peek()}");
        bool popped = history.TryPop(out string? lastPage);
        Console.WriteLine($"TryPop succeeded? {popped}");
        Console.WriteLine($"Popped page: {lastPage ?? "null"}");
        Console.WriteLine($"History count: {history.Count}");
    }
}
