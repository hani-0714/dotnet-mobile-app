namespace Cbt.Mobile.Views.Controls;

public partial class NumericKeypad : ContentView
{
    public static readonly BindableProperty TargetTextProperty =
        BindableProperty.Create(nameof(TargetText), typeof(string), typeof(NumericKeypad), string.Empty, BindingMode.TwoWay);

    public string TargetText
    {
        get => (string)GetValue(TargetTextProperty);
        set => SetValue(TargetTextProperty, value);
    }

    public static readonly BindableProperty MaxLengthProperty =
        BindableProperty.Create(nameof(MaxLength), typeof(int), typeof(NumericKeypad), 6);

    public int MaxLength
    {
        get => (int)GetValue(MaxLengthProperty);
        set => SetValue(MaxLengthProperty, value);
    }

    public NumericKeypad() => InitializeComponent();

    void OnKeyTapped(object? sender, TappedEventArgs e)
    {
        if (e.Parameter is not string digit) return;
        var text = TargetText ?? string.Empty;
        if (text.Length >= MaxLength) return;
        TargetText = text + digit;
    }

    void OnBackspaceClicked(object sender, EventArgs e)
    {
        var text = TargetText ?? string.Empty;
        if (text.Length > 0)
            TargetText = text[..^1];
    }
}
