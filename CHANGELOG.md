# Changelog

## 2.0.0 (2026/12/22)
[Full Changelog](https://github.com/FabriBertani/Plugin.Maui.PrivacyGlass/compare/v1.0.0...v2.0.0)

**Implemented enhancements:**
- Added .NET MAUI 10 and 11 support to all platforms.
- Dropped .NET MAUI 9 targets. .NET 9 apps should remain on the latest package release that includes .NET 9 assets.
- Updated sample projects.
- Added a GitHub Actions workflow for NuGet publishing to improve transparency and traceability.
- Replaced `BlurEffect`/`BlurPlatformEffect` with `PrivacyGlassViewHandler` on Android, iOS, Mac Catalyst, and Windows, including:
    - Overlay blur.
    - Theme updates.
    - A black fallback cover when native blur cannot be applied.
- Introduced `PrivacyGlassRegistry` and `PrivacyGlassService`, register them from `UsePrivacyGlass()`, and stop using `PrivacyGlassView` as the default `IPrivacyGlass` implementation.
- Added `IPrivacyGlass.IsProtected` and `SetProtected(bool)`, set the default `PrivacyGlassView.IsProtected` to true, and replaced `KeepScreenOn` with `ExcludeFromGlobalToggle` while keeping the old members obsolete.

## 1.0.0 (2025/09/25)

First public version.