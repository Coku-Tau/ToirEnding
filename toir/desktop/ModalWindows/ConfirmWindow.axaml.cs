using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Tmds.DBus.Protocol;

namespace Desktop.ModalWindows;

public partial class ConfirmWindow : Window
{
    public ConfirmWindow(string msg)
    {
        InitializeComponent();
        MessageText.Text = msg;
    }

    private void Yes_Click(object? sender, RoutedEventArgs e) => Close(true);
    private void No_Click(object? sender, RoutedEventArgs e) => Close(false);
}