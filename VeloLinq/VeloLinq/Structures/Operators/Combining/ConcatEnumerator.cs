using VeloLinq.Interfaces;
using VeloLinq.Structures.Abstractions;

namespace VeloLinq.Structures.Operators;

/// <summary>
/// Enumerates all elements of a first sequence followed by all elements of a second sequence.
/// </summary>
/// <typeparam name="T">The type of elements in the concatenated sequence.</typeparam>
/// <typeparam name="TFirstEnumerator">The enumerator type for the first sequence.</typeparam>
/// <typeparam name="TSecondSource">The source type for the second sequence.</typeparam>
/// <typeparam name="TSecondEnumerator">The enumerator type for the second sequence.</typeparam>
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

    /// <inheritdoc />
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

    /// <inheritdoc />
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

    /// <inheritdoc />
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
