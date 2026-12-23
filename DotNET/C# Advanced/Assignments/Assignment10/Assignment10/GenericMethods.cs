namespace Assignment10;

static class GenericMethods
{
    // Q4. A generic method declares its own type parameter.
    public static void Swap<T>(ref T first, ref T second)
    {
        (first, second) = (second, first);
    }

    // Q5
    public static T FindMax<T>(T[] values) where T : IComparable<T>
    {
        if (values.Length == 0)
            throw new ArgumentException("Enter at least one value.", nameof(values));

        T max = values[0];
        for (int i = 1; i < values.Length; i++)
        {
            if (Comparer<T>.Default.Compare(values[i], max) > 0)
                max = values[i];
        }

        return max;
    }

    // Q7. struct requires a non-nullable value type.
    public static T ValueOnly<T>(T value) where T : struct => value;

    // Q8. class requires a non-nullable reference type.
    public static T ReferenceOnly<T>(T value) where T : class => value;

    // Q9. new() requires a public parameterless constructor.
    public static T Create<T>() where T : new() => new T();

    // Q10. An interface constraint requires the specified interface.
    public static int Compare<T>(T first, T second) where T : IComparable<T>
        => first.CompareTo(second);

    // Q11. T must be Animal or a class derived from it.
    public static string GetName<T>(T animal) where T : Animal => animal.Name;

    // Q12. Separate constraints with commas and put new() last.
    public static T CreateAnimal<T>() where T : Animal, new() => new T();
}

abstract class Animal
{
    public abstract string Name { get; set; }
}

class Dog : Animal
{
    public override string Name { get; set; } = "Dog";
}
