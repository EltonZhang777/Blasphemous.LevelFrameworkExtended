#nullable enable
using System;

namespace Blasphemous.LevelFrameworkExtended.Components;

/// <summary>
/// Keeps one flag subscription attached only while its owner is initialized and active.
/// </summary>
/// <remarks>
/// A component can receive <c>OnEnable</c> before the modifier initializes it, and it can be
/// disabled and re-enabled any number of times. Both orders are remembered here, and the subscribe
/// and unsubscribe delegates run only on an actual state transition, so a handler is never attached
/// twice or released when it was not attached. Disposal is final; later lifecycle calls do nothing.
/// </remarks>
internal sealed class FoldedLadderSubscription
{
    private readonly Action _subscribe;
    private readonly Action _unsubscribe;
    private bool _initialized;
    private bool _active;
    private bool _disposed;

    /// <summary>Creates a subscription controller around one event's add and remove delegates.</summary>
    internal FoldedLadderSubscription(Action subscribe, Action unsubscribe)
    {
        _subscribe = subscribe ?? throw new ArgumentNullException(nameof(subscribe));
        _unsubscribe = unsubscribe ?? throw new ArgumentNullException(nameof(unsubscribe));
    }

    /// <summary>Whether the handlers are currently attached to the event.</summary>
    internal bool IsSubscribed { get; private set; }

    /// <summary>Records initialization and the owner's current active state.</summary>
    /// <param name="active">Whether the initialized owner is active in the hierarchy and enabled.</param>
    internal void Initialize(bool active)
    {
        if (_disposed)
        {
            return;
        }

        _initialized = true;
        _active = active;
        Synchronize();
    }

    /// <summary>Records an owner enable or disable and attaches or detaches as needed.</summary>
    /// <param name="active">Whether the owner is now active in the hierarchy and enabled.</param>
    internal void SetActive(bool active)
    {
        if (_disposed)
        {
            return;
        }

        _active = active;
        Synchronize();
    }

    /// <summary>Detaches the handlers and ignores all later lifecycle calls.</summary>
    internal void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _active = false;
        _disposed = true;
        Detach();
    }

    private void Synchronize()
    {
        if (_initialized && _active)
        {
            if (!IsSubscribed)
            {
                _subscribe();
                IsSubscribed = true;
            }
        }
        else
        {
            Detach();
        }
    }

    private void Detach()
    {
        if (!IsSubscribed)
        {
            return;
        }

        _unsubscribe();
        IsSubscribed = false;
    }
}
