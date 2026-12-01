using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public struct OrderedEnumerator<T, TSource, TEnumerator, TComparer> : IVeloEnumerator<T>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
    where TComparer : struct, IOrderedComparer<T>
{
    private readonly TSource _source;
    private readonly TComparer _comparer;
    private IndexedValue<T>[]? _items;
    private int _index;

    public readonly T Current => _items![_index].Value;

    internal OrderedEnumerator(TSource source, TComparer comparer)
    {
        _source = source;
        _comparer = comparer;
        _items = null;
        _index = -1;
    }

    public bool MoveNext()
    {
        if (_items is null)
        {
            List<IndexedValue<T>> buffer = [with(_source.Info.ExactCount ?? 0)];
            TEnumerator enumerator = _source.GetEnumerator();
            int itemIndex = 0;
            try
            {
                while (enumerator.MoveNext())
                {
                    buffer.Add(new IndexedValue<T>(enumerator.Current, itemIndex));
                    itemIndex = checked(itemIndex + 1);
                }
            }
            finally
            {
                enumerator.Dispose();
            }

            IndexedValue<T>[] items = buffer.ToArray();
            IComparer<IndexedValue<T>> comparer = _comparer.CreateKeyComparer(items);
            Array.Sort(items, new StableIndexComparer<T>(comparer));
            _items = items;
        }

        int next = _index + 1;
        if (next >= _items.Length)
        {
            _index = _items.Length;
            return false;
        }

        _index = next;
        return true;
    }

    public readonly void Dispose() { }
}
