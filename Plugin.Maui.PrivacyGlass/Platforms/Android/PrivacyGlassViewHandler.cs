using Android.Graphics;
using Microsoft.Maui.Handlers;
using Microsoft.Maui.Platform;
using Plugin.Maui.PrivacyGlass.Controls;

namespace Plugin.Maui.PrivacyGlass.Handlers;

public partial class PrivacyGlassViewHandler
{
    private const float BlurRadius = 48f;

    /// <inheritdoc />
    protected override void ConnectHandler(ContentViewGroup platformView)
    {
        base.ConnectHandler(platformView);

        UpdateProtection();
    }

    /// <inheritdoc />
    protected override void DisconnectHandler(ContentViewGroup platformView)
    {
        ReleasePlatformProtection();

        base.DisconnectHandler(platformView);
    }

    private partial void UpdatePlatformProtection(PrivacyGlassView view)
    {
        if (PlatformView is null)
        {
            view.SetProtectionApplied(false);

            return;
        }

        if (!OperatingSystem.IsAndroidVersionAtLeast(31))
        {
            view.SetProtectionApplied(false);

            return;
        }

        if (view.IsProtected)
        {
            PlatformView.SetRenderEffect(RenderEffect.CreateBlurEffect(BlurRadius, BlurRadius, Shader.TileMode.Decal!));

            view.SetProtectionApplied(true);
        }
        else
        {
            PlatformView.SetRenderEffect(null);

            view.SetProtectionApplied(false);
        }
    }

    private partial void ReleasePlatformProtection()
    {
        if (OperatingSystem.IsAndroidVersionAtLeast(31))
            PlatformView?.SetRenderEffect(null);

        if (VirtualView is PrivacyGlassView view)
            view.SetProtectionApplied(false);
    }
}