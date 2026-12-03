using System.Buffers;
using System.Xml.Linq;
using VeloLinq.Interfaces;

namespace VeloLinq.Structures.Xml.Operators;

/// <summary>
/// Value-type enumerator that yields <see cref="XNode"/> elements sorted in XML document order using pooled buffers.
/// </summary>
/// <typeparam name="T">The <see cref="XNode"/> subtype of elements in the sequence.</typeparam>
/// <typeparam name="TEnumerator">The enumerator type of the underlying sequence.</typeparam>
public struct XmlInDocumentOrderEnumerator<T, TEnumerator> : IVeloEnumerator<T>
    where T : XNode
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private TEnumerator _outer;
    private readonly int _initialCapacity;
    private T[]? _buffer;
    private int _count;
    private int _index;
    private bool _initialized;

    internal XmlInDocumentOrderEnumerator(TEnumerator outer, int initialCapacity)
    {
        _outer = outer;
        _initialCapacity = initialCapacity;
        _buffer = null;
        _count = 0;
        _index = -1;
        _initialized = false;
    }

    /// <inheritdoc />
    public readonly T Current => _buffer![_index];

    /// <inheritdoc />
    public bool MoveNext()
    {
        if (!_initialized)
        {
            Initialize();
        }

        int next = _index + 1;
        if (next < _count)
        {
            _index = next;
            return true;
        }

        return false;
    }

    private void Initialize()
    {
        _initialized = true;
        T[] buffer = ArrayPool<T>.Shared.Rent(Math.Max(16, _initialCapacity));
        int count = 0;

        try
        {
            while (_outer.MoveNext())
            {
                if (count == buffer.Length)
                {
                    T[] next = ArrayPool<T>.Shared.Rent(buffer.Length * 2);
                    Array.Copy(buffer, 0, next, 0, count);
                    ArrayPool<T>.Shared.Return(buffer, clearArray: true);
                    buffer = next;
                }

                buffer[count++] = _outer.Current;
            }
        }
        catch
        {
            ArrayPool<T>.Shared.Return(buffer, clearArray: true);
            throw;
        }
        finally
        {
            _outer.Dispose();
        }

        if (count == 0)
        {
            ArrayPool<T>.Shared.Return(buffer, clearArray: true);
            _buffer = null;
            _count = 0;
            return;
        }

        if (count > 1)
        {
            Array.Sort(buffer, 0, count, XNode.DocumentOrderComparer);
        }

        _buffer = buffer;
        _count = count;
    }

    /// <inheritdoc />
    public void Dispose()
    {
        T[]? buffer = _buffer;
        if (buffer is not null)
        {
            _buffer = null;
            ArrayPool<T>.Shared.Return(buffer, clearArray: true);
        }
        else if (!_initialized)
        {
            _outer.Dispose();
        }
    }
}
