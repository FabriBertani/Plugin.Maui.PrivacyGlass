namespace Plugin.Maui.PrivacyGlass;

/// <summary>
/// Provides access to the default <see cref="IPrivacyGlass"/> implementation.
/// </summary>
public static class PrivacyGlass
{
    private static IPrivacyGlass? _defaultImplementation;
    private static PrivacyGlassRegistry? _registry;

    /// <summary>
    /// Gets the default <see cref="IPrivacyGlass"/> instance registered by <c>UsePrivacyGlass()</c>.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// Thrown when <c>UsePrivacyGlass()</c> has not been called.
    /// </exception>
    public static IPrivacyGlass Default => _defaultImplementation
        ?? throw new InvalidOperationException("PrivacyGlass is not initialized. Call UsePrivacyGlass() in MauiProgram before using IPrivacyGlass.");

    internal static bool IsInitialized => _defaultImplementation is not null && _registry is not null;

    internal static PrivacyGlassRegistry Registry => _registry
        ?? throw new InvalidOperationException("PrivacyGlass is not initialized. Call UsePrivacyGlass() in MauiProgram before using PrivacyGlassView.");

    internal static void SetDefault(IPrivacyGlass implementation, PrivacyGlassRegistry registry)
    {
        _defaultImplementation = implementation ?? throw new ArgumentNullException(nameof(implementation));

        _registry = registry ?? throw new ArgumentNullException(nameof(registry));
    }
}