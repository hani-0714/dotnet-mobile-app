namespace Cbt.Mobile;

public partial class App : Application
{
    public const double MobileWidth = 390;
    public const double MobileHeight = 700;

    public App()
    {
        InitializeComponent();
        UserAppTheme = AppTheme.Light;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell())
        {
            Title = "Koperasi Tentera",
            Width = MobileWidth,
            Height = MobileHeight,
            MinimumWidth = MobileWidth,
            MinimumHeight = MobileHeight,
            X = 100,
            Y = 40
        };
    }
}
