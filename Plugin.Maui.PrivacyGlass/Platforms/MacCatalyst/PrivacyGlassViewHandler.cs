using Microsoft.Maui.Platform;
using Plugin.Maui.PrivacyGlass.Controls;
using UIKit;

namespace Plugin.Maui.PrivacyGlass.Handlers;

public partial class PrivacyGlassViewHandler
{
    private UIVisualEffectView? _blurView;
    private EventHandler<AppThemeChangedEventArgs>? _themeChangedHandler;

    /// <inheritdoc />
    protected override void ConnectHandler(Microsoft.Maui.Platform.ContentView platformView)
    {
        base.ConnectHandler(platformView);

        SubscribeToThemeChanges();

        UpdateProtection();
    }

    /// <inheritdoc />
    protected override void DisconnectHandler(Microsoft.Maui.Platform.ContentView platformView)
    {
        ReleasePlatformProtection();

        UnsubscribeFromThemeChanges();

        base.DisconnectHandler(platformView);
    }

    private partial void UpdatePlatformProtection(PrivacyGlassView view)
    {
        if (!view.IsProtected)
        {
            RemoveBlurView();

            view.SetProtectionApplied(false);

            return;
        }

        var overlayView = TryGetOverlayPlatformView(view);
        if (overlayView is null)
        {
            view.SetProtectionApplied(false);

            return;
        }

        overlayView.BackgroundColor = UIColor.Clear;

        EnsureBlurView(overlayView);

        view.SetProtectionApplied(_blurView is not null);
    }

    private partial void ReleasePlatformProtection()
    {
        RemoveBlurView();

        if (VirtualView is PrivacyGlassView view)
            view.SetProtectionApplied(false);
    }

    private void EnsureBlurView(UIView overlayView)
    {
        if (_blurView is null)
        {
            _blurView = new UIVisualEffectView(CreateBlurEffect())
            {
                TranslatesAutoresizingMaskIntoConstraints = false,

                UserInteractionEnabled = false
            };
        }
        else
        {
            _blurView.Effect = CreateBlurEffect();
        }

        if (_blurView.Superview != overlayView)
        {
            _blurView.RemoveFromSuperview();
            overlayView.AddSubview(_blurView);

            NSLayoutConstraint.ActivateConstraints(
            [
                _blurView.TopAnchor.ConstraintEqualTo(overlayView.TopAnchor),
                _blurView.LeadingAnchor.ConstraintEqualTo(overlayView.LeadingAnchor),
                _blurView.BottomAnchor.ConstraintEqualTo(overlayView.BottomAnchor),
                _blurView.TrailingAnchor.ConstraintEqualTo(overlayView.TrailingAnchor)
            ]);
        }
    }

    private void RemoveBlurView()
    {
        _blurView?.RemoveFromSuperview();

        _blurView = null;
    }

    private static UIBlurEffect CreateBlurEffect()
    {
        var style = Application.Current?.RequestedTheme == AppTheme.Dark
            ? UIBlurEffectStyle.SystemMaterialDark
            : UIBlurEffectStyle.SystemMaterialLight;

        return UIBlurEffect.FromStyle(style);
    }

    private UIView? TryGetOverlayPlatformView(PrivacyGlassView view)
    {
        if (MauiContext is null)
            return null;

        view.Overlay.Handler ??= view.Overlay.ToHandler(MauiContext);

        return view.Overlay.Handler?.PlatformView as UIView;
    }

    private void SubscribeToThemeChanges()
    {
        if (Application.Current is null || _themeChangedHandler is not null)
            return;

        _themeChangedHandler = (_, _) => UpdateProtection();

        Application.Current.RequestedThemeChanged += _themeChangedHandler;
    }

    private void UnsubscribeFromThemeChanges()
    {
        if (Application.Current is null || _themeChangedHandler is null)
            return;

        Application.Current.RequestedThemeChanged -= _themeChangedHandler;

        _themeChangedHandler = null;
    }
}