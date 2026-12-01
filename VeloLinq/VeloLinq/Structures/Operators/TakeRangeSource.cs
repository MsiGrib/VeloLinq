using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public readonly struct TakeRangeSource<T, TSource, TEnumerator>
    : IVeloSource<T, TakeRangeEnumerator<T, TEnumerator>>
    where TSource : struct, IVeloSource<T, TEnumerator>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TSource _source;
    private readonly Range _range;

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

    public TakeRangeEnumerator<T, TEnumerator> GetEnumerator()
        => new(_source.GetEnumerator(), _range, _source.Info.ExactCount);

    public int Count()
    {
        if (Info.ExactCount is int exact)
            return exact;
        var enumerator = GetEnumerator();
        return VeloTerminals.Count<T, TakeRangeEnumerator<T, TEnumerator>>(ref enumerator);
    }
}

public struct TakeRangeEnumerator<T, TEnumerator> : IVeloEnumerator<T>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TEnumerator _source;
    private readonly Range _range;
    private List<T>? _buffer;
    private int _skipRemaining;
    private int _takeRemaining;
    private int _bufferIndex;
    private int _bufferEnd;
    private bool _initialized;
    private readonly bool _streamingMode;
    private bool _finished;
    private bool _sourceDisposed;

    public T Current { get; private set; }

    internal TakeRangeEnumerator(TEnumerator source, Range range, int? exactSourceCount)
    {
        _source = source;
        _range = range;
        _buffer = null;
        _bufferIndex = 0;
        _bufferEnd = 0;
        _initialized = false;
        _sourceDisposed = false;
        Current = default!;

        // For known-length sources (arrays, lists and count-preserving pipelines), even
        // from-end ranges can stream directly without allocating a temporary buffer.
        if (exactSourceCount is int count)
        {
            int start = Math.Clamp(range.Start.GetOffset(count), 0, count);
            int end = Math.Clamp(range.End.GetOffset(count), 0, count);
            _skipRemaining = start;
            _takeRemaining = Math.Max(0, end - start);
            _streamingMode = true;
            _finished = _takeRemaining == 0;
            return;
        }

        _skipRemaining = range.Start.IsFromEnd ? 0 : range.Start.Value;
        _takeRemaining = range.End.IsFromEnd || range.Start.IsFromEnd
            ? -1
            : Math.Max(0, range.End.Value - range.Start.Value);
        _streamingMode = !range.Start.IsFromEnd && !range.End.IsFromEnd;
        _finished = (!_range.Start.IsFromEnd && !_range.End.IsFromEnd
                && _range.Start.Value >= _range.End.Value)
            || (_range.Start.IsFromEnd && _range.Start.Value == 0)
            || (_range.Start.IsFromEnd && _range.End.IsFromEnd
                && _range.End.Value >= _range.Start.Value);
    }

    public bool MoveNext()
    {
        if (_buffer is null)
            throw new InvalidOperationException();

        if (_finished)
            return false;

        if (_streamingMode)
            return MoveNextFromStart();

        EnsureBuffered();
        if (_bufferIndex >= _bufferEnd)
        {
            _finished = true;
            return false;
        }

        Current = _buffer[_bufferIndex++];

        return true;
    }

    private bool MoveNextFromStart()
    {
        if (!_initialized)
        {
            _initialized = true;
            while (_skipRemaining > 0 && _source.MoveNext())
                _skipRemaining--;
            if (_skipRemaining > 0 || _takeRemaining <= 0)
            {
                _finished = true;
                DisposeSource();
                return false;
            }
        }

        if (_takeRemaining <= 0 || !_source.MoveNext())
        {
            _finished = true;
            DisposeSource();
            return false;
        }

        _takeRemaining--;
        Current = _source.Current;
        if (_takeRemaining == 0)
        {
            // The final value is still returned; release the upstream iterator immediately.
            DisposeSource();
        }
        return true;
    }

    private void EnsureBuffered()
    {
        if (_initialized)
            return;

        _initialized = true;
        List<T> all = [];
        try
        {
            while (_source.MoveNext())
                all.Add(_source.Current);
        }
        finally
        {
            DisposeSource();
        }

        int count = all.Count;
        int start = Math.Clamp(_range.Start.GetOffset(count), 0, count);
        int end = Math.Clamp(_range.End.GetOffset(count), 0, count);
        _buffer = all;
        _bufferIndex = start;
        _bufferEnd = Math.Max(start, end);
    }

    private void DisposeSource()
    {
        if (_sourceDisposed)
            return;
        _sourceDisposed = true;
        _source.Dispose();
    }

    public void Dispose()
    {
        DisposeSource();
        _buffer = null;
        _finished = true;
    }
}
