using Plugin.Maui.PrivacyGlass.Controls;

namespace Plugin.Maui.PrivacyGlass;

/// <summary>
/// Default <see cref="IPrivacyGlass"/> implementation that updates registered views.
/// </summary>
internal sealed class PrivacyGlassService(PrivacyGlassRegistry registry) : IPrivacyGlass
{
    private readonly PrivacyGlassRegistry _registry = registry ?? throw new ArgumentNullException(nameof(registry));
    private bool _isProtected = true;

    public bool IsProtected => _isProtected;

    public void SetProtected(bool isProtected)
    {
        void Apply()
        {
            _isProtected = isProtected;

            foreach (var view in _registry.Snapshot(TryGetCurrentWindow()))
            {
                if (!view.ExcludeFromGlobalToggle)
                    view.IsProtected = isProtected;
            }
        }

        if (MainThread.IsMainThread)
            Apply();
        else
            MainThread.BeginInvokeOnMainThread(Apply);
    }

    [Obsolete("Use SetProtected(bool) to apply a single protection state. TogglePrivacyGlass inverts the service-level flag.")]
    public void TogglePrivacyGlass() => SetProtected(!_isProtected);

    private static Window? TryGetCurrentWindow()
    {
        var application = Application.Current;

        if (application is null)
            return null;

        foreach (var window in application.Windows)
        {
            if (window.Page is not null)
                return window;
        }

        return application.Windows.Count > 0 ? application.Windows[0] : null;
    }
}