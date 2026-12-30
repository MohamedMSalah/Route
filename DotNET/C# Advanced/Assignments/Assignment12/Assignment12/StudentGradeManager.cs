internal static class StudentGradeManager
{
    public static void Run()
    {
        List<int> grades = [85, 92, 78, 95, 88, 70, 100, 65]; 
        Console.WriteLine($"Grades: {string.Join(", ", grades)}");
        Console.WriteLine($"Count: {grades.Count}");
        Console.WriteLine($"First grade: {grades.First()}");
        Console.WriteLine($"Last grade: {grades.Last()}");
        grades.Sort();
        Console.WriteLine($"Ascending: {string.Join(", ", grades)}");
        int firstAbove90 = grades.FirstOrDefault(grade => grade > 90);
        Console.WriteLine($"First grade above 90: {firstAbove90}");
        List<int> failingGrades = grades.Where(grade => grade < 75).ToList();
        Console.WriteLine($"Failing grades (below 75): {string.Join(", ", failingGrades)}");
        grades.RemoveAll(grade => grade < 75);
        Console.WriteLine($"After removing failing grades: {string.Join(", ", grades)}");
        Console.WriteLine($"Any grade equals 100? {grades.Any(grade => grade == 100)}");
        List<string> gradeLabels = grades.Select(grade => $"Grade: {grade}").ToList();
        Console.WriteLine($"Grade labels: {string.Join(", ", gradeLabels)}");
    }
}
