namespace Assignment10;

// Q2
class Container<T> : IRepository<T>
{
    private readonly List<T> items = new();

    public void Add(T item) => items.Add(item);

    public T Get(int index) => items[index];
}

// Q3. Multiple type parameters let a class take more than one type argument.
class Pair<TKey, TValue>
{
    public TKey Key { get; }
    public TValue Value { get; }

    public Pair(TKey key, TValue value)
    {
        Key = key;
        Value = value;
    }
}

// Q6. A generic interface defines a contract that uses a type parameter.
interface IRepository<T>
{
    void Add(T item);
    T Get(int index);
}

// Q14
class SafeList<T>
{
    private readonly List<T> items = new();

    public void Add(T item) => items.Add(item);

    public T? Get(int index)
    {
        return index >= 0 && index < items.Count ? items[index] : default;
    }
}

// Q15. out marks an output type. Covariance lets a Dog producer act as an Animal producer.
interface IProducer<out T>
{
    T Get();
}

// Q16. in marks an input type. Contravariance lets an Animal consumer act as a Dog consumer.
interface IConsumer<in T>
{
    void Take(T item);
}

// Q18. Each closed generic type has its own static state.
static class Counter<T>
{
    public static int Count { get; set; }
}

// Q19. A derived class can supply a type or pass its own type parameter.
class NameContainer : Container<string>
{
}
