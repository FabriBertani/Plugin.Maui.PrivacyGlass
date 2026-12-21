using Microsoft.Maui.Handlers;
using Plugin.Maui.PrivacyGlass.Controls;

namespace Plugin.Maui.PrivacyGlass.Handlers;

/// <summary>
/// Maps <see cref="PrivacyGlassView"/> protection state onto the platform handler.
/// </summary>
public partial class PrivacyGlassViewHandler : ContentViewHandler
{
    /// <summary>
    /// Property mapper for <see cref="PrivacyGlassView"/>.
    /// </summary>
    public static new readonly IPropertyMapper<PrivacyGlassView, PrivacyGlassViewHandler> Mapper =
        new PropertyMapper<PrivacyGlassView, PrivacyGlassViewHandler>(ContentViewHandler.Mapper)
        {
            [nameof(PrivacyGlassView.IsProtected)] = MapIsProtected
        };

    /// <summary>
    /// Initializes a new instance of the <see cref="PrivacyGlassViewHandler"/> class.
    /// </summary>
    public PrivacyGlassViewHandler() : base(Mapper)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="PrivacyGlassViewHandler"/> class.
    /// </summary>
    /// <param name="mapper">The property mapper to use.</param>
    public PrivacyGlassViewHandler(IPropertyMapper mapper) : base(mapper)
    {
    }

    /// <summary>
    /// Applies or clears platform protection for the current virtual view.
    /// </summary>
    public static void MapIsProtected(PrivacyGlassViewHandler handler, PrivacyGlassView view)
    {
        handler.UpdateProtection();
    }

    internal void UpdateProtection()
    {
        if (VirtualView is not PrivacyGlassView view)
            return;

        UpdatePlatformProtection(view);
    }

    private partial void UpdatePlatformProtection(PrivacyGlassView view);

    private partial void ReleasePlatformProtection();
}