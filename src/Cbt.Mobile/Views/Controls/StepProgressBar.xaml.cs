namespace Cbt.Mobile.Views.Controls;

public partial class StepProgressBar : ContentView
{
    public static readonly BindableProperty ActiveStepProperty =
        BindableProperty.Create(nameof(ActiveStep), typeof(int), typeof(StepProgressBar), 1, propertyChanged: OnStepChanged);

    public static readonly BindableProperty TotalStepsProperty =
        BindableProperty.Create(nameof(TotalSteps), typeof(int), typeof(StepProgressBar), 4, propertyChanged: OnStepChanged);

    public int ActiveStep
    {
        get => (int)GetValue(ActiveStepProperty);
        set => SetValue(ActiveStepProperty, value);
    }

    public int TotalSteps
    {
        get => (int)GetValue(TotalStepsProperty);
        set => SetValue(TotalStepsProperty, value);
    }

    public StepProgressBar() => InitializeComponent();

    static void OnStepChanged(BindableObject bindable, object _, object __)
    {
        if (bindable is StepProgressBar bar)
            bar.Rebuild();
    }

    void Rebuild()
    {
        BarLayout.Children.Clear();
        BarLayout.ColumnDefinitions.Clear();

        for (var i = 1; i <= TotalSteps; i++)
        {
            BarLayout.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            var box = new BoxView
            {
                HeightRequest = 4,
                Color = i <= ActiveStep
                    ? Color.FromArgb("#43A047")
                    : Color.FromArgb("#E0E0E0"),
                CornerRadius = 2,
                HorizontalOptions = LayoutOptions.Fill
            };
            BarLayout.Add(box, i - 1, 0);
        }
    }
}
