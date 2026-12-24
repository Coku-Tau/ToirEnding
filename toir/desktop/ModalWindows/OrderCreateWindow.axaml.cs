using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Desktop.Services;
using Shared;

namespace Desktop.ModalWindows;

public partial class OrderCreateWindow : Window
{
    public OrderCreateWindow()
    {
        InitializeComponent();
        StartPicker.SelectedDate = DateTime.Today;
        EndPicker.SelectedDate = DateTime.Today.AddDays(1);
    }

    private void TypeBox_Changed(object? sender, SelectionChangedEventArgs e)
    {
        if (ReasonBox == null) return;
        var isEmergency = (TypeBox.SelectedItem as ComboBoxItem)?.Content?.ToString() == "аварийная";
        ReasonBox.IsVisible = isEmergency;
    }

    private async void Save_Click(object? sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(EqBox.Text) || string.IsNullOrWhiteSpace(DescBox.Text) || string.IsNullOrWhiteSpace(ToBox.Text))
        {
            ErrText.Text = "Заполните id оборудования, id типа ТО и описание";
            return;
        }

        var type = (TypeBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "аварийная";

        if (type == "аварийная" && string.IsNullOrWhiteSpace(ReasonBox.Text))
        {
            ErrText.Text = "Для аварийной заявки обязательно укажите причину";
            return;
        }

        var start = DateOnly.FromDateTime(StartPicker.SelectedDate!.Value.Date);
        var end = DateOnly.FromDateTime(EndPicker.SelectedDate!.Value.Date);

        var priority = (PriorityBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "высокий";
        var reason = type == "аварийная" ? ReasonBox.Text.Trim() : null;
        var eq = int.Parse(EqBox.Text);
        var to = int.Parse(ToBox.Text);
        var req = new WorkOrderRequest(
            EquipmentId: eq,
            MaintenanceType: to,
            Type: type,
            Description: DescBox.Text.Trim(),
            Priority: priority,
            Reason: reason,
            PlannedStart: start,
            PlannedEnd: end
        );

        var res = await ApiSvc.PostAsync<CreatedResponse>("work-orders", req);
        if (res.Success) Close(true);
        else ErrText.Text = string.IsNullOrWhiteSpace(res.Message) ? "Ошибка создания заявки" : res.Message;
    }

    private void Cancel_Click(object? sender, RoutedEventArgs e) => Close(false);
}