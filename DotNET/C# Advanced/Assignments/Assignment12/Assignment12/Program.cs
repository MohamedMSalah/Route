namespace Assignment12;

internal class Program
{
    private static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        RunExercise("Ex 1: Student Grade Manager", StudentGradeManager.Run);
        RunExercise("Ex 2: Leaderboard", Leaderboard.Run);
        RunExercise("Ex 3: Phone Book", PhoneBook.Run);
        RunExercise("Ex 4: Unique Email Validator", UniqueEmailValidator.Run);
        RunExercise("Ex 5: Print Queue Simulator", PrintQueueSimulator.Run);
        RunExercise("Ex 6: Browser History (Undo)", BrowserHistory.Run);
    }

    private static void RunExercise(string title, Action exercise)
    {
        Console.WriteLine($"\n========== {title} ==========");
        exercise();
    }
}
