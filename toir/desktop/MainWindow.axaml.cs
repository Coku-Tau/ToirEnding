using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Desktop;
using Desktop.Views;
using Shared;

namespace desktop;

public partial class MainWindow : Window
{
    public MainWindow(LoginResponse user)
    {
        InitializeComponent();
        UserInfo.Text = $"{user.Name}: {user.Role} ({user.Workshop})";
        AvatarTxt.Text = string.Concat(user.Name.Split(' ').Take(2).Select(s => s[0]));
        Navigate("Dashboard", "Главная");
    }

    public async void ShowToast(string msg, bool isError = false)
    {
        ToastBanner.Background = isError ? Brushes.Crimson :  Brushes.SeaGreen;
        ToastText.Text = msg;
        ToastBanner.IsVisible = true;
        await Task.Delay(2500);
        ToastBanner.IsVisible = false;
    }

    private void Navigate(string tag, string title)
    {
        Breadcrumbs.Text = tag == "Dashboard" ? "Главная" : $"Главная / {title}";
        foreach (var btn in MenuPanel.Children.OfType<Button>())
            btn.Background = btn.Tag?.ToString() == tag ? Brushes.HotPink : Brushes.LightPink;
        ContentArea.Content = tag switch
        {
            "Dashboard" => new DashboardView(),
            "Equipment" => new EquipmentView(),
            "Orders" => new WorkOrdersView(),
            "Schedule" => new ScheduleView(),
            "Materials" => new MaterialView(),
            "Brigades" => new BrigadesView(),
            "Reports" => new ReportsView(),
            _ => new DashboardView()
        };
    }
    private void Nav_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button b) Navigate(b.Tag!.ToString()!, b.Content!.ToString()!);
    }
    private void Refresh_Click(object? sender, RoutedEventArgs e)
    {
        var active = MenuPanel.Children.OfType<Button>().FirstOrDefault(b => Equals(b.Background, Brushes.SteelBlue));
        if (active != null) Navigate(active.Tag!.ToString()!, active.Content!.ToString()!);
        ShowToast("Данные обновлены");
    }
    private void ExitBtn_OnClick(object? sender, RoutedEventArgs e)
    {
        new LoginWindow().Show();
        Close();
    }

    private void Window_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.F5) Refresh_Click(sender, e);
        if (e.KeyModifiers == KeyModifiers.Control && e.Key == Key.N) Navigate("Orders", "Заявки");
    }
}