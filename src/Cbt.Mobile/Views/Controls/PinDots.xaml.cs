namespace Cbt.Mobile.Views.Controls;

public partial class PinDots : ContentView
{
    public static readonly BindableProperty LengthProperty =
        BindableProperty.Create(nameof(Length), typeof(int), typeof(PinDots), 0,
            propertyChanged: (b, _, _) => ((PinDots)b).Refresh());

    public int Length
    {
        get => (int)GetValue(LengthProperty);
        set => SetValue(LengthProperty, value);
    }

    public PinDots() => InitializeComponent();

    void Refresh()
    {
        var dots = new[] { Dot1, Dot2, Dot3, Dot4, Dot5, Dot6 };
        for (var i = 0; i < dots.Length; i++)
            dots[i].Text = i < Length ? "●" : "";
    }
}
