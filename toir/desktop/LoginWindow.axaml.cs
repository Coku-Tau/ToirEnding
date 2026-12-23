using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using desktop;
using Desktop.Services;
using Shared;

namespace Desktop;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
    }

    private async void LoginBtn_OnClick(object? sender, RoutedEventArgs e)
    {
        ErrorTxt.IsVisible = false;
        if (string.IsNullOrWhiteSpace(EmailBox.Text) || !EmailBox.Text.Contains("@"))
        {
            ShowError("Введите корректный email");
            return;
        }

        if (string.IsNullOrWhiteSpace(PasswordBox.Text))
        {
            ShowError("Пароль обязателен");
            return;
        }
        LoginBtn.IsEnabled = false;
        LoginBtn.Content = "Загрузка";

        try
        {
            var result = await ApiSvc.PostAsync<LoginResponse>(
                "auth/login",
                new LoginRequest("ivanov.ii@pmz.ru", "Ivanov2026!"));
               // new LoginRequest(EmailBox.Text, PasswordBox.Text));
            if (result.Success == true)
            {
                var user = result.Data;
                new MainWindow(user).Show();
                Close();
            }
            else
                ShowError(result.Message);
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
        }
        finally
        {
            LoginBtn.IsEnabled = true;
            LoginBtn.Content = "Войти";
        }
    }

    private void ShowError(string msg)
    {
        ErrorTxt.Text = msg;
        ErrorTxt.IsVisible = true;
    }
}