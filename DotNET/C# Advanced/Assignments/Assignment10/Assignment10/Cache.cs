namespace Assignment10;

// Q20
class Cache<TKey, TValue> where TKey : notnull
{
    private readonly Dictionary<TKey, (TValue Value, DateTimeOffset? ExpiresAt)> entries = new();

    public void Add(TKey key, TValue value, TimeSpan? lifetime = null)
    {
        entries[key] = (value, DateTimeOffset.UtcNow + lifetime);
    }

    public TValue? Get(TKey key)
    {
        return Contains(key) ? entries[key].Value : default;
    }

    public bool Remove(TKey key)
    {
        return Contains(key) && entries.Remove(key);
    }

    public bool Contains(TKey key)
    {
        if (!entries.TryGetValue(key, out var entry))
            return false;

        if (entry.ExpiresAt is DateTimeOffset expiresAt && expiresAt <= DateTimeOffset.UtcNow)
        {
            entries.Remove(key);
            return false;
        }

        return true;
    }
}
