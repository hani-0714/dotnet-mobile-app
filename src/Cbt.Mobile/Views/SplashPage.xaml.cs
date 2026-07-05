namespace Cbt.Mobile.Views;

public partial class SplashPage
{
    private bool _navigated;

    public SplashPage() => InitializeComponent();

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (_navigated) return;
        _navigated = true;
        try
        {
            await Task.Delay(2500);
            await Shell.Current.GoToAsync("//welcome");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Splash navigation failed: {ex.Message}");
        }
    }
}
