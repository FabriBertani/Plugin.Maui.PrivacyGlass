using Microsoft.Maui.Platform;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Plugin.Maui.PrivacyGlass.Controls;
using WinUIBorder = Microsoft.UI.Xaml.Controls.Border;
using WinUIBrush = Microsoft.UI.Xaml.Media.Brush;
using WinUIColor = Windows.UI.Color;
using MauiApplication = Microsoft.Maui.Controls.Application;

namespace Plugin.Maui.PrivacyGlass.Handlers;

public partial class PrivacyGlassViewHandler
{
    private WinUIBrush? _previousBackground;
    private FrameworkElement? _overlayElement;
    private EventHandler<AppThemeChangedEventArgs>? _themeChangedHandler;

    /// <inheritdoc />
    protected override void ConnectHandler(ContentPanel platformView)
    {
        base.ConnectHandler(platformView);

        SubscribeToThemeChanges();

        UpdateProtection();
    }

    /// <inheritdoc />
    protected override void DisconnectHandler(ContentPanel platformView)
    {
        ReleasePlatformProtection();

        UnsubscribeFromThemeChanges();

        base.DisconnectHandler(platformView);
    }

    private partial void UpdatePlatformProtection(PrivacyGlassView view)
    {
        if (!view.IsProtected)
        {
            RestoreOverlayBackground();

            view.SetProtectionApplied(false);

            return;
        }

        var overlayElement = TryGetOverlayPlatformView(view);
        if (overlayElement is null || !TrySetBackground(overlayElement, CreateBrush()))
        {
            RestoreOverlayBackground();

            view.SetProtectionApplied(false);

            return;
        }

        view.SetProtectionApplied(true);
    }

    private partial void ReleasePlatformProtection()
    {
        RestoreOverlayBackground();

        if (VirtualView is PrivacyGlassView view)
            view.SetProtectionApplied(false);
    }

    private FrameworkElement? TryGetOverlayPlatformView(PrivacyGlassView view)
    {
        if (MauiContext is null)
            return null;

        view.Overlay.Handler ??= view.Overlay.ToHandler(MauiContext);

        return view.Overlay.Handler?.PlatformView as FrameworkElement;
    }

    private bool TrySetBackground(FrameworkElement element, WinUIBrush brush)
    {
        if (_overlayElement != element)
        {
            RestoreOverlayBackground();

            _overlayElement = element;

            _previousBackground = GetBackground(element);
        }

        switch (element)
        {
            case Panel panel:
                panel.Background = brush;
                return true;
            case Control control:
                control.Background = brush;
                return true;
            case WinUIBorder border:
                border.Background = brush;
                return true;
            default:
                return false;
        }
    }

    private void RestoreOverlayBackground()
    {
        if (_overlayElement is null)
            return;

        switch (_overlayElement)
        {
            case Panel panel:
                panel.Background = _previousBackground;
                break;
            case Control control:
                control.Background = _previousBackground;
                break;
            case WinUIBorder border:
                border.Background = _previousBackground;
                break;
        }

        _overlayElement = null;
        _previousBackground = null;
    }

    private static WinUIBrush? GetBackground(FrameworkElement element) =>
        element switch
        {
            Panel panel => panel.Background,
            Control control => control.Background,
            WinUIBorder border => border.Background,
            _ => null
        };

    private static AcrylicBrush CreateBrush()
    {
        var dark = MauiApplication.Current?.RequestedTheme == AppTheme.Dark;

        return new AcrylicBrush
        {
            TintColor = dark ? WinUIColor.FromArgb(255, 0, 0, 0) : WinUIColor.FromArgb(255, 255, 255, 255),
            TintOpacity = 0.85,
            TintLuminosityOpacity = 0.85
        };
    }

    private void SubscribeToThemeChanges()
    {
        if (MauiApplication.Current is null || _themeChangedHandler is not null)
            return;

        _themeChangedHandler = (_, _) => UpdateProtection();

        MauiApplication.Current.RequestedThemeChanged += _themeChangedHandler;
    }

    private void UnsubscribeFromThemeChanges()
    {
        if (MauiApplication.Current is null || _themeChangedHandler is null)
            return;

        MauiApplication.Current.RequestedThemeChanged -= _themeChangedHandler;

        _themeChangedHandler = null;
    }
}