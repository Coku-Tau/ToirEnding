using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Desktop.Services;
using Shared;

namespace Desktop.ModalWindows;

public partial class ScheduleCreateWindow : Window
{
    public ScheduleCreateWindow()
    {
        InitializeComponent();
        Title = "Новая запись";
        PlanPicker.SelectedDate = DateTime.Today;
    }

    private async void Save_Click(object? sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(EqBox.Text) || string.IsNullOrWhiteSpace(TypeBox.Text))
        { 
            ErrText.Text = "Заполните обязательные поля: id оборудования и id типа ТО";
            return;
        }
        var planDate = DateOnly.FromDateTime(PlanPicker.SelectedDate!.Value.Date);

        
        int eq = int.Parse(EqBox.Text);
        int to = int.Parse(TypeBox.Text);

        var req = new ScheduleRequest("запланировано", eq, to, planDate, null);

        var res = await ApiSvc.PostAsync<CreatedResponse>("schedule", req);

        if (res.Success) Close(true);
        else ErrText.Text = res.Message;
    }

    private void Cancel_Click(object? sender, RoutedEventArgs e) => Close(false);
}
