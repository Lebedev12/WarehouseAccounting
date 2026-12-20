using Avalonia.Controls;

namespace WarehouseAccounting;

public partial class DialogWindow : Window
{
    public string ColorValue { get; set; } = "PowderBlue";

    public int WidthValue { get; set; } = 600;  

    public bool IsApplied { get; private set; }
    public DialogWindow()
    {
        InitializeComponent();
    }

    public DialogWindow(string color, int width) : this()
    {
        ColorValue = color;
        WidthValue = width;

        RadioPowderBlue.IsChecked = color == "PowderBlue";
        RadioWhite.IsChecked = color == "White";
        RadioBeige.IsChecked = color == "Beige";

        Radio600.IsChecked = width == 600;
        Radio700.IsChecked = width == 700;
        Radio800.IsChecked = width == 800;

        ChangeDialogBackground();
    }

    private void ChangeDialogBackground()
    {
        if (ColorValue == "White")
            DialogBackgroundColor.Background = Avalonia.Media.Brushes.White;

        else if (ColorValue == "PowderBlue")
            DialogBackgroundColor.Background = Avalonia.Media.Brushes.PowderBlue;

        else if (ColorValue == "Beige")
            DialogBackgroundColor.Background = Avalonia.Media.Brushes.Beige;
    }

    private void ApplyButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
{
    if (RadioWhite.IsChecked == true)
        ColorValue = "White";
    else if (RadioPowderBlue.IsChecked == true)
        ColorValue = "PowderBlue";
    else if (RadioBeige.IsChecked == true)
        ColorValue = "Beige";

    if (Radio600.IsChecked == true)
        WidthValue = 600;
    else if (Radio700.IsChecked == true)
        WidthValue = 700;
    else if (Radio800.IsChecked == true)
        WidthValue = 800;

    IsApplied = true;
    Close();
}
    private void CancelButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Close();
    }
}