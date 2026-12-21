using Plugin.Maui.PrivacyGlass.Controls;

namespace Plugin.Maui.PrivacyGlass;

/// <summary>
/// Tracks live <see cref="PrivacyGlassView"/> instances without keeping them alive.
/// </summary>
internal sealed class PrivacyGlassRegistry
{
    private readonly Lock _gate = new();
    private readonly List<WeakReference<PrivacyGlassView>> _views = [];

    public void Register(PrivacyGlassView view)
    {
        ArgumentNullException.ThrowIfNull(view);

        lock (_gate)
        {
            Prune_NoLock();

            foreach (var reference in _views)
            {
                if (reference.TryGetTarget(out var existing) && ReferenceEquals(existing, view))
                    return;
            }

            _views.Add(new WeakReference<PrivacyGlassView>(view));
        }
    }

    public void Unregister(PrivacyGlassView view)
    {
        ArgumentNullException.ThrowIfNull(view);

        lock (_gate)
        {
            _views.RemoveAll(reference =>
                !reference.TryGetTarget(out var existing) || ReferenceEquals(existing, view));
        }
    }

    public IReadOnlyList<PrivacyGlassView> Snapshot(Window? window)
    {
        lock (_gate)
        {
            Prune_NoLock();

            var live = new List<PrivacyGlassView>(_views.Count);

            foreach (var reference in _views)
            {
                if (!reference.TryGetTarget(out var view))
                    continue;

                if (window is not null && view.Window is not null && !ReferenceEquals(view.Window, window))
                    continue;

                live.Add(view);
            }

            return live;
        }
    }

    private void Prune_NoLock()
    {
        _views.RemoveAll(reference => !reference.TryGetTarget(out _));
    }
}