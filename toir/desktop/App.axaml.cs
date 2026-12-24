using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Desktop;
using Shared;

namespace desktop;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            //desktop.MainWindow = new LoginWindow();
            desktop.MainWindow = new MainWindow(new LoginResponse("Джигли Пуфф", "Мастер покемонов", "для цеха Клэрифи"));
        }

        base.OnFrameworkInitializationCompleted();
    }
}