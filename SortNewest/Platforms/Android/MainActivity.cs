using Android.App;
using Android.Content.PM;
using Android.Views;

namespace SortNewest;

[Activity(Name = "uk.co.dbak91.sortnewest.MainActivity", Theme = "@style/dbak91_splash_theme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, Exported = true,
    WindowSoftInputMode = SoftInput.AdjustResize,
    ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode |
                           ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
    protected override void OnCreate(global::Android.OS.Bundle? savedInstanceState)
    {
        Dbak91Splash.RestoreTheme(this);
        base.OnCreate(savedInstanceState);
        Dbak91Splash.RestoreBackground(this);
    }
}
