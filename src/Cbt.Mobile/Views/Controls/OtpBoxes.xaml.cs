namespace Cbt.Mobile.Views.Controls;

public partial class OtpBoxes : ContentView
{
    public static readonly BindableProperty CodeProperty =
        BindableProperty.Create(nameof(Code), typeof(string), typeof(OtpBoxes), string.Empty, BindingMode.TwoWay,
            propertyChanged: (b, _, _) => ((OtpBoxes)b).Refresh());

    public string Code
    {
        get => (string)GetValue(CodeProperty);
        set => SetValue(CodeProperty, value);
    }

    public OtpBoxes() => InitializeComponent();

    void Refresh()
    {
        var code = Code ?? string.Empty;
        Dot1.Text = code.Length > 0 ? "●" : "";
        Dot2.Text = code.Length > 1 ? "●" : "";
        Dot3.Text = code.Length > 2 ? "●" : "";
        Dot4.Text = code.Length > 3 ? "●" : "";
    }
}
