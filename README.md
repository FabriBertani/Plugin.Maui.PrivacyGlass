![](Assets/plugin.maui.privacyglass_128x128.png)

# Plugin.Maui.PrivacyGlass
[![NuGet](https://img.shields.io/nuget/v/Plugin.Maui.PrivacyGlass.svg?label=NuGet)](https://www.nuget.org/packages/Plugin.Maui.PrivacyGlass) [![NuGet Downloads](https://img.shields.io/nuget/dt/Plugin.Maui.PrivacyGlass)](https://www.nuget.org/packages/Plugin.Maui.PrivacyGlass/#versions-body-tab) [![Buy Me a Coffee](https://img.shields.io/badge/support-buy%20me%20a%20coffee-FFDD00)](https://buymeacoffee.com/fabribertani)

`Plugin.Maui.PrivacyGlass` is a lightweight, cross-platform plugin for .NET MAUI that obscures wrapped content with a native blur overlay.

Use it when you want to hide values on screen until the user authenticates or opts in. The overlay is a visual control: it does not block screenshots, screen recording, or operating-system app-switcher snapshots.

## Platforms Supported
| Platform           |    Version    |
|--------------------|:-------------:|
| .NET MAUI Android  |   API 31+     |
| .NET MAUI iOS      |   iOS 15+     |
| Mac Catalyst       |   17.0+       |
| Windows            | 10.0.17763+   |

## Version 2.0.0

### What's new?
- Added .NET MAUI 10 and 11 support to all platforms.
- Dropped .NET MAUI 9 targets. .NET 9 apps should remain on the latest package release that includes .NET 9 assets.
- Updated sample projects.
- Added a GitHub Actions workflow for NuGet publishing to improve transparency and traceability.

See the [full changelog for v2.0.0 here](https://github.com/FabriBertani/Plugin.Maui.PrivacyGlass/releases/tag/v2.0.0).

## Installation
`Plugin.Maui.PrivacyGlass` is available via NuGet. Get the latest package and install it in your solution:

```bash
dotnet add package Plugin.Maui.PrivacyGlass --version 2.0.0
```

Initialize the plugin in your `MauiProgram` class. `UsePrivacyGlass()` registers the `PrivacyGlassView` handler and `IPrivacyGlass`:

```csharp
using Plugin.Maui.PrivacyGlass;

public static MauiApp CreateMauiApp()
{
    var builder = MauiApp.CreateBuilder();

    builder
        .UseMauiApp<App>()
        .ConfigureFonts(fonts =>
        {
            fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
        })
        .UsePrivacyGlass();

    return builder.Build();
}
```

## Migrating from 1.0.0

- Call `UsePrivacyGlass()` before using `PrivacyGlassView` or `IPrivacyGlass`. Missing initialization now fails closed.
- `IsProtected` defaults to `true`.
- Prefer `IPrivacyGlass.SetProtected(bool)` over `TogglePrivacyGlass()`.
- Prefer `ExcludeFromGlobalToggle` over `KeepScreenOn`.
- `TogglePrivacyGlass()` and `KeepScreenOn` remain available as obsolete aliases.

## Using Plugin.Maui.PrivacyGlass

### Including the XAML namespace

To use the plugin in XAML, add the following `xmlns` to your page or view:

```xml
xmlns:privacyglass="clr-namespace:Plugin.Maui.PrivacyGlass.Controls;assembly=Plugin.Maui.PrivacyGlass"
```

### Using the PrivacyGlassView

Wrap the content you want to protect inside a `PrivacyGlassView`:

```xml
<privacyglass:PrivacyGlassView>
    <VerticalStackLayout>
        <Label
            HorizontalOptions="Center"
            HorizontalTextAlignment="Center"
            LineBreakMode="WordWrap"
            FontSize="Medium"
            TextColor="Black"
            Text="Very sensitive information!" />
        <Label
            HorizontalOptions="Center"
            HorizontalTextAlignment="Center"
            LineBreakMode="WordWrap"
            FontSize="Large"
            FontAttributes="Bold"
            TextColor="Red"
            Text="DO NOT SHARE!" />
    </VerticalStackLayout>
</privacyglass:PrivacyGlassView>
```
> **Note**: `PrivacyGlassView` protection **is enabled by default** in version 2.0. Set `IsProtected="False"` to show the content.

You can use the `IsProtected` property to toggle protection on or off:

| Unprotected content | Content protected |
|---------------------|:-----------------:|
| `<privacyglass:PrivacyGlassView IsProtected="False">`| `<privacyglass:PrivacyGlassView IsProtected="True"> `|
| ![content not protected](Assets/image.png) | ![content protected](Assets/image-1.png) |

---
If you have multiple instances of the `PrivacyGlassView` on your page and want to protect or reveal all at once, inject `IPrivacyGlass` and call `SetProtected`:

```csharp
private readonly IPrivacyGlass _privacyGlass;

public MainPage(IPrivacyGlass privacyGlass)
{
    InitializeComponent();

    _privacyGlass = privacyGlass;
}

private void ShowHideAll_Clicked(object? sender, EventArgs e)
{
    _privacyGlass.SetProtected(!_privacyGlass.IsProtected);
}
```
| Multiple unprotected content | Multiple content protected |
|-------------------|:------------------:|
| ![multiple content not protected](Assets/image-2.png) | ![multiple content protected](Assets/image-3.png) |

---
Imagine you want to protect something behind a paywall or keep content secret until a user action. Set `ExcludeFromGlobalToggle="True"` so `IPrivacyGlass.SetProtected` does not change that view:

```xml
<Border
    StrokeThickness="2"
    Stroke="Black"
    StrokeShape="RoundRectangle 20"
    Padding="5">
    <Grid>
        <privacyglass:PrivacyGlassView
            IsProtected="True"
            ExcludeFromGlobalToggle="True">
            <!-- Super secret content here... -->
        </privacyglass:PrivacyGlassView>
        <Label
            VerticalOptions="Center"
            HorizontalOptions="Center"
            FontSize="Large"
            Text="Subscribe to unlock!" />
    </Grid>
</Border>
```
![super secret protected content](Assets/image-4.png)



## Sample
Refer to the [PrivacyGlassSample](https://github.com/FabriBertani/Plugin.Maui.PrivacyGlass/tree/main/samples/PrivacyGlassSample) for a detailed implementation of this plugin, which will give you a complete understanding of its usage.

## Contributions
Feel free to open an [Issue](https://github.com/FabriBertani/Plugin.Maui.PrivacyGlass/issues) if you encounter any bugs or submit a PR to contribute improvements or fixes. Your contributions are greatly appreciated.

## License
Plugin.Maui.PrivacyGlass is licensed under the [MIT](https://github.com/FabriBertani/Plugin.Maui.PrivacyGlass/blob/main/LICENSE) license.