namespace Plugin.Maui.PrivacyGlass;

/// <summary>
/// Controls privacy protection for registered <c>PrivacyGlassView</c> instances.
/// </summary>
public interface IPrivacyGlass
{
    /// <summary>
    /// Gets the current application-wide protection state applied by <see cref="SetProtected"/>.
    /// </summary>
    bool IsProtected { get; }

    /// <summary>
    /// Applies a single protection state to every registered view that is not excluded from global updates.
    /// </summary>
    /// <param name="isProtected"><see langword="true"/> to protect content; <see langword="false"/> to reveal it.</param>
    void SetProtected(bool isProtected);

    /// <summary>
    /// Toggles the application-wide protection state.
    /// </summary>
    /// <remarks>
    /// Prefer <see cref="SetProtected"/> so mixed per-view state is replaced with one explicit value.
    /// </remarks>
    [Obsolete("Use SetProtected(bool) to apply a single protection state. TogglePrivacyGlass inverts the service-level flag.")]
    void TogglePrivacyGlass();
}
