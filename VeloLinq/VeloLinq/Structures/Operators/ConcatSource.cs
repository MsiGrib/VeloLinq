using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

public readonly struct ConcatSource<T, TFirstSource, TFirstEnumerator, TSecondSource, TSecondEnumerator>
    : IVeloSource<T, ConcatEnumerator<T, TFirstEnumerator, TSecondSource, TSecondEnumerator>>
    where TFirstSource : struct, IVeloSource<T, TFirstEnumerator>
    where TFirstEnumerator : struct, IVeloEnumerator<T>
    where TSecondSource : struct, IVeloSource<T, TSecondEnumerator>
    where TSecondEnumerator : struct, IVeloEnumerator<T>
{
    private readonly TFirstSource _first;
    private readonly TSecondSource _second;

    public SequenceInfo Info => _first.Info.AfterConcat(_second.Info);

    internal ConcatSource(TFirstSource first, TSecondSource second)
    {
        _first = first;
        _second = second;
    }

    public ConcatEnumerator<T, TFirstEnumerator, TSecondSource, TSecondEnumerator> GetEnumerator()
        => new(_first.GetEnumerator(), _second);

    public int Count()
    {
        if (Info.ExactCount is int exact)
            return exact;
        var enumerator = GetEnumerator();
        return VeloTerminals.Count<T, ConcatEnumerator<T, TFirstEnumerator, TSecondSource, TSecondEnumerator>>(ref enumerator);
    }
}

public struct ConcatEnumerator<T, TFirstEnumerator, TSecondSource, TSecondEnumerator> : IVeloEnumerator<T>
    where TFirstEnumerator : struct, IVeloEnumerator<T>
    where TSecondSource : struct, IVeloSource<T, TSecondEnumerator>
    where TSecondEnumerator : struct, IVeloEnumerator<T>
{
    private TFirstEnumerator _first;
    private readonly TSecondSource _secondSource;
    private TSecondEnumerator _second;
    private bool _firstFinished;
    private bool _firstDisposed;
    private bool _secondInitialized;
    private bool _finished;

    public T Current { get; private set; }

    internal ConcatEnumerator(TFirstEnumerator first, TSecondSource secondSource)
    {
        _first = first;
        _secondSource = secondSource;
        _second = default;
        _firstFinished = false;
        _firstDisposed = false;
        _secondInitialized = false;
        _finished = false;
        Current = default!;
    }

    public bool MoveNext()
    {
        if (_finished)
            return false;

        if (!_firstFinished)
        {
            if (_first.MoveNext())
            {
                Current = _first.Current;
                return true;
            }

            _firstFinished = true;
            _first.Dispose();
            _firstDisposed = true;
        }

        if (!_secondInitialized)
        {
            _second = _secondSource.GetEnumerator();
            _secondInitialized = true;
        }

        if (!_second.MoveNext())
        {
            _finished = true;
            return false;
        }

        Current = _second.Current;
        return true;
    }

    public void Dispose()
    {
        if (!_firstDisposed)
        {
            _first.Dispose();
            _firstDisposed = true;
        }

        if (_secondInitialized)
        {
            _second.Dispose();
            _secondInitialized = false;
        }
    }
}
