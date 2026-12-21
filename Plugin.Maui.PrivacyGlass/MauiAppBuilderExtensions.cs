using Plugin.Maui.PrivacyGlass.Controls;
using Plugin.Maui.PrivacyGlass.Handlers;

namespace Plugin.Maui.PrivacyGlass;

/// <summary>
/// MauiApp builder extensions for Plugin.Maui.PrivacyGlass.
/// </summary>
public static class MauiAppBuilderExtensions
{
    /// <summary>
    /// Registers PrivacyGlass handlers and services. Call this from <c>MauiProgram</c> before building the app.
    /// </summary>
    /// <param name="builder">The MAUI application builder.</param>
    /// <returns>The same <paramref name="builder"/> instance so calls can be chained.</returns>
    public static MauiAppBuilder UsePrivacyGlass(this MauiAppBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.ConfigureMauiHandlers(handlers =>
        {
            handlers.AddHandler<PrivacyGlassView, PrivacyGlassViewHandler>();
        });

        var registry = new PrivacyGlassRegistry();
        var service = new PrivacyGlassService(registry);
        PrivacyGlass.SetDefault(service, registry);

        builder.Services.AddSingleton(registry);
        builder.Services.AddSingleton<IPrivacyGlass>(service);

        return builder;
    }
}