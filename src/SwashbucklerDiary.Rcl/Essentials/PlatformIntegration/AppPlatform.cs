using System.Text.Json.Serialization;

namespace SwashbucklerDiary.Rcl.Essentials
{
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "$platform")]
    [JsonDerivedType(typeof(WindowsAppPlatform), "Windows")]
    [JsonDerivedType(typeof(AndroidAppPlatform), "Android")]
    [JsonDerivedType(typeof(IOSAppPlatform), "iOS")]
    [JsonDerivedType(typeof(MacOSAppPlatform), "macOS")]
    [JsonDerivedType(typeof(BrowserAppPlatform), "Browser")]
    [JsonDerivedType(typeof(LinuxAppPlatform), "Linux")]
    [JsonDerivedType(typeof(BlazorWebAssemblyAppPlatform), "BlazorWebAssembly")]
    [JsonDerivedType(typeof(BlazorServerAppPlatform), "BlazorServer")]
    [JsonDerivedType(typeof(MauiWinUIPackagedAppPlatform), "MauiWinUIPackaged")]
    [JsonDerivedType(typeof(MauiWinUIUnpackagedAppPlatform), "MauiWinUIUnpackaged")]
    [JsonDerivedType(typeof(MauiAndroidAppPlatform), "MauiAndroid")]
    [JsonDerivedType(typeof(MauiIOSAppPlatform), "MauiIOS")]
    [JsonDerivedType(typeof(MauiMacCatalystAppPlatform), "MauiMacCatalyst")]
    [JsonDerivedType(typeof(GtkLinuxAppPlatform), "GtkLinux")]
    public abstract record AppPlatform(AppOperatingSystem OS)
    {
        public sealed override string ToString() => GetType().Name.TrimEnd("AppPlatform").ToString();
    }

    public record UnknownAppPlatform() : AppPlatform(AppOperatingSystem.Unknown);
    public record WindowsAppPlatform() : AppPlatform(AppOperatingSystem.Windows);
    public record AndroidAppPlatform() : AppPlatform(AppOperatingSystem.Android);
    public record IOSAppPlatform() : AppPlatform(AppOperatingSystem.iOS);
    public record MacOSAppPlatform() : AppPlatform(AppOperatingSystem.macOS);
    public record BrowserAppPlatform() : AppPlatform(AppOperatingSystem.Browser);
    public record LinuxAppPlatform() : AppPlatform(AppOperatingSystem.Linux);

    public record MauiWinUIPackagedAppPlatform() : WindowsAppPlatform;
    public record MauiWinUIUnpackagedAppPlatform() : WindowsAppPlatform;
    public record MauiAndroidAppPlatform() : AndroidAppPlatform;
    public record MauiIOSAppPlatform() : IOSAppPlatform;
    public record MauiMacCatalystAppPlatform() : MacOSAppPlatform;

    public record BlazorWebAssemblyAppPlatform() : BrowserAppPlatform;
    public record BlazorServerAppPlatform() : BrowserAppPlatform;

    public record GtkLinuxAppPlatform() : LinuxAppPlatform;

    public enum AppOperatingSystem
    {
        Unknown,
        Windows,
        Android,
        iOS,
        macOS,
        Browser,
        Linux
    }
}
