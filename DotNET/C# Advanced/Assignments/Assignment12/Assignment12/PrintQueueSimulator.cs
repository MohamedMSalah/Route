internal static class PrintQueueSimulator
{
    public static void Run()
    {
        Queue<string> printQueue = new();
        string[] documents = ["Report.pdf", "Invoice.pdf", "Letter.docx", "Resume.pdf", "Photo.jpg"];
        foreach (string document in documents) printQueue.Enqueue(document);
        Console.WriteLine($"Queue: {string.Join(" -> ", printQueue)}");
        Console.WriteLine($"Count: {printQueue.Count}");
        if (printQueue.TryPeek(out string? nextDocument))
            Console.WriteLine($"Next document (Peek): {nextDocument}");
        while (printQueue.TryDequeue(out string? document))
            Console.WriteLine($"Printing: {document}");
        Console.WriteLine($"Queue count after processing: {printQueue.Count}");
        bool dequeued = printQueue.TryDequeue(out string? remainingDocument);
        Console.WriteLine($"TryDequeue on empty queue succeeded? {dequeued}");
        Console.WriteLine($"Returned document: {remainingDocument ?? "null"}");
    }
}
