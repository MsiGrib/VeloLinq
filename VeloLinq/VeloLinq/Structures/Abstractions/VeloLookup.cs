using System.Collections;

namespace VeloLinq.Structures.Abstractions;

internal readonly struct KeyWrapper<TKey>
{
    internal readonly TKey Value;
    internal KeyWrapper(TKey value) => Value = value;
}

internal sealed class KeyWrapperComparer<TKey> : IEqualityComparer<KeyWrapper<TKey>>
{
    private readonly IEqualityComparer<TKey> _comparer;
    internal KeyWrapperComparer(IEqualityComparer<TKey>? comparer)
        => _comparer = comparer ?? EqualityComparer<TKey>.Default;

    public bool Equals(KeyWrapper<TKey> x, KeyWrapper<TKey> y)
        => _comparer.Equals(x.Value, y.Value);

    public int GetHashCode(KeyWrapper<TKey> obj)
        => obj.Value is null ? 0 : _comparer.GetHashCode(obj.Value);
}

internal sealed class VeloGrouping<TKey, TElement> : IGrouping<TKey, TElement>, ICollection<TElement>
{
    private readonly List<TElement> _items = [];
    public TKey Key { get; }
    public int Count => _items.Count;
    public bool IsReadOnly => true;
    internal List<TElement> Items => _items;

    internal VeloGrouping(TKey key) => Key = key;
    internal void Add(TElement value) => _items.Add(value);
    public bool Contains(TElement item) => _items.Contains(item);
    public void CopyTo(TElement[] array, int arrayIndex) => _items.CopyTo(array, arrayIndex);
    void ICollection<TElement>.Add(TElement item) => throw new NotSupportedException();
    void ICollection<TElement>.Clear() => throw new NotSupportedException();
    bool ICollection<TElement>.Remove(TElement item) => throw new NotSupportedException();
    public IEnumerator<TElement> GetEnumerator() => _items.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

internal sealed class VeloGroupJoinGrouping<TOuter, TInner> : IGrouping<TOuter, TInner>
{
    private readonly IEnumerable<TInner> _elements;

    public TOuter Key { get; }

    internal VeloGroupJoinGrouping(TOuter key, IEnumerable<TInner> elements)
    {
        Key = key;
        _elements = elements;
    }

    public IEnumerator<TInner> GetEnumerator() => _elements.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

internal sealed class LookupCache<TKey, TElement>
{
    private readonly Dictionary<KeyWrapper<TKey>, VeloGrouping<TKey, TElement>> _map;
    private readonly List<VeloGrouping<TKey, TElement>> _groups = [];

    internal IReadOnlyList<VeloGrouping<TKey, TElement>> Groups => _groups;

    internal LookupCache(IEqualityComparer<TKey>? comparer)
        => _map = [with(new KeyWrapperComparer<TKey>(comparer))];

    internal void Add(TKey key, TElement value)
    {
        var wrapped = new KeyWrapper<TKey>(key);
        if (!_map.TryGetValue(wrapped, out VeloGrouping<TKey, TElement>? group))
        {
            group = new VeloGrouping<TKey, TElement>(key);
            _map.Add(wrapped, group);
            _groups.Add(group);
        }
        group.Add(value);
    }

    internal bool TryGet(TKey key, out VeloGrouping<TKey, TElement>? group)
        => _map.TryGetValue(new KeyWrapper<TKey>(key), out group);
}

internal sealed class VeloLookup<TKey, TElement> : ILookup<TKey, TElement>
{
    private readonly LookupCache<TKey, TElement> _cache;
    internal VeloLookup(LookupCache<TKey, TElement> cache) => _cache = cache;

    public int Count => _cache.Groups.Count;
    public IEnumerable<TElement> this[TKey key]
        => _cache.TryGet(key, out VeloGrouping<TKey, TElement>? group) ? group! : Array.Empty<TElement>();
    public bool Contains(TKey key) => _cache.TryGet(key, out _);
    public IEnumerator<IGrouping<TKey, TElement>> GetEnumerator()
    {
        foreach (VeloGrouping<TKey, TElement> group in _cache.Groups)
            yield return group;
    }
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
