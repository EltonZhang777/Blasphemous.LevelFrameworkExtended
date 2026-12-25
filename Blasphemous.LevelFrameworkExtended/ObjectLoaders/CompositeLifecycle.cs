#nullable enable
using System;

namespace Blasphemous.LevelFrameworkExtended.ObjectLoaders;

/// <summary>
/// Owns the published result and attach-or-cleanup lifecycle of a two-part composite load.
/// </summary>
/// <typeparam name="T">The loader result resource type.</typeparam>
/// <remarks>
/// This type has no Unity references so the discard rules can be exercised offline. A composite
/// first accepts its base result. Only that accepted base can be published. If the addition is
/// missing, the published result is cleared before the base is deactivated and destroyed exactly
/// once; a later rejection or addition cannot reuse the discarded base. A complete pair is
/// attached exactly once through the supplied callback, which also receives the offset policy.
/// </remarks>
internal sealed class CompositeLifecycle<T>
    where T : class
{
    private enum Stage
    {
        Empty,
        BaseAccepted,
        Attached,
        Discarded,
    }

    private readonly bool _preserveOffset;
    private readonly Action<T, T, bool> _attach;
    private readonly Action<T> _deactivate;
    private readonly Action<T> _destroy;
    private Stage _stage;
    private T? _result;

    /// <summary>Creates a lifecycle around the concrete loader's resource operations.</summary>
    /// <param name="preserveOffset">Offset policy passed to the attach callback.</param>
    /// <param name="attach">Attaches a complete addition below the accepted base.</param>
    /// <param name="deactivate">Deactivates a base that must not remain usable.</param>
    /// <param name="destroy">Destroys a base that must not remain usable.</param>
    internal CompositeLifecycle(
        bool preserveOffset,
        Action<T, T, bool> attach,
        Action<T> deactivate,
        Action<T> destroy)
    {
        _preserveOffset = preserveOffset;
        _attach = attach ?? throw new ArgumentNullException(nameof(attach));
        _deactivate = deactivate ?? throw new ArgumentNullException(nameof(deactivate));
        _destroy = destroy ?? throw new ArgumentNullException(nameof(destroy));
    }

    /// <summary>The accepted placement root, or <see langword="null"/> when nothing is published.</summary>
    internal T? Result => _result;

    /// <summary>Publishes a non-null base result once; a null base leaves the lifecycle empty.</summary>
    /// <param name="baseObject">The base loader's result, or <see langword="null"/> when it failed.</param>
    internal void AcceptBase(T? baseObject)
    {
        if (_stage != Stage.Empty || baseObject == null)
        {
            return;
        }

        _result = baseObject;
        _stage = Stage.BaseAccepted;
    }

    /// <summary>Attaches a complete pair or discards the accepted base when its addition is missing.</summary>
    /// <param name="addition">The addition loader's result, or <see langword="null"/> when it failed.</param>
    internal void AcceptAddition(T? addition)
    {
        if (_stage == Stage.BaseAccepted && addition == null && _result != null)
        {
            T discarded = _result;
            _result = null;
            _stage = Stage.Discarded;
            try
            {
                _deactivate(discarded);
            }
            finally
            {
                _destroy(discarded);
            }

            return;
        }

        if (_stage != Stage.BaseAccepted || addition == null || _result == null)
        {
            return;
        }

        _stage = Stage.Attached;
        _attach(_result, addition, _preserveOffset);
    }
}
