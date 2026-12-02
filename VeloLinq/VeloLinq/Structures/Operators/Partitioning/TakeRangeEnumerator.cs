using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Enumerates a slice of elements from an inner sequence specified by a <see cref="Range"/>.
/// </summary>
/// <typeparam name="T">The type of elements in the sequence.</typeparam>
/// <typeparam name="TEnumerator">The underlying enumerator type.</typeparam>
public struct TakeRangeEnumerator<T, TEnumerator> : IVeloEnumerator<T>
    where TEnumerator : struct, IVeloEnumerator<T>
{
    private TEnumerator _source;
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

    /// <inheritdoc />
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

    /// <inheritdoc />
    public bool MoveNext()
    {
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

        Current = _buffer![_bufferIndex++];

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

    /// <inheritdoc />
    public void Dispose()
    {
        DisposeSource();
        _buffer = null;
        _finished = true;
    }
}
