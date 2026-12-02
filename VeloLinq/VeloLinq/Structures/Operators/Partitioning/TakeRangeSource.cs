using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Represents a sequence source that slices an inner source using a <see cref="Range"/>.
/// </summary>
/// <typeparam name="T">The type of elements in the sequence.</typeparam>
/// <typeparam name="TSource">The underlying source type.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
public readonly struct TakeRangeSource<T, TSource, TEnumerator>
    : IVeloSource<T, TakeRangeEnumerator<T, TEnumerator>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly Range _range;

    /// <inheritdoc />
    public SequenceInfo Info
    {
        get
        {
            SequenceInfo info = _source.Info;
            if (info.ExactCount is int count)
            {
                int start = Math.Clamp(_range.Start.GetOffset(count), 0, count);
                int end = Math.Clamp(_range.End.GetOffset(count), 0, count);
                int length = Math.Max(0, end - start);
                return new SequenceInfo(length, length, false, length == 0, info.IsSortedAscending);
            }

            bool staticallyEmpty = info.IsKnownEmpty || info.ExactCount == 0
                || (!_range.Start.IsFromEnd && !_range.End.IsFromEnd
                    && _range.Start.Value >= _range.End.Value)
                || (_range.Start.IsFromEnd && _range.Start.Value == 0)
                || (_range.Start.IsFromEnd && _range.End.IsFromEnd
                    && _range.End.Value >= _range.Start.Value);

            int? upstreamBound = info.UpperBound ?? info.ExactCount;
            int? bound;
            if (staticallyEmpty)
            {
                bound = 0;
            }
            else if (_range.Start.IsFromEnd && _range.End.IsFromEnd)
            {
                bound = _range.Start.Value - _range.End.Value;
            }
            else if (_range.Start.IsFromEnd)
            {
                bound = Math.Min(_range.Start.Value, _range.End.Value);
            }
            else if (_range.End.IsFromEnd)
            {
                bound = upstreamBound is int maximum
                    ? Math.Max(0, maximum - _range.Start.Value - _range.End.Value)
                    : null;
            }
            else if (upstreamBound is int maximum)
            {
                int start = Math.Clamp(_range.Start.Value, 0, maximum);
                int end = Math.Clamp(_range.End.Value, 0, maximum);
                bound = Math.Max(0, end - start);
            }
            else
            {
                bound = Math.Max(0, _range.End.Value - _range.Start.Value);
            }

            return new SequenceInfo(staticallyEmpty ? 0 : null, bound, false,
                staticallyEmpty, info.IsSortedAscending);
        }
    }

    internal TakeRangeSource(TSource source, Range range)
    {
        _source = source;
        _range = range;
    }

    /// <inheritdoc />
    public TakeRangeEnumerator<T, TEnumerator> GetEnumerator()
        => new(_source.GetEnumerator(), _range, _source.Info.ExactCount);

    /// <inheritdoc />
    public int Count()
    {
        if (Info.ExactCount is int exact)
            return exact;
        TakeRangeEnumerator<T, TEnumerator> enumerator = GetEnumerator();
        return VeloTerminals.Count<T, TakeRangeEnumerator<T, TEnumerator>>(ref enumerator);
    }
}
