using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using Desktop.Services;
using Shared;

namespace Desktop.ModalWindows;

public partial class EquipEditWindow : Window
{
    private readonly EquipmentResponse? _eq;
    private bool IsEdit => _eq != null;

    public EquipEditWindow(EquipmentResponse? eq = null)
    {
        InitializeComponent();
        _eq = eq;
        Title = IsEdit ? $"Редактирование: {_eq!.InventoryNumber}" : "Новое оборудование";
        ComPicker.SelectedDate = DateTime.Today;
        OpPicker.SelectedDate = DateTime.Today;
    }

    private async void Window_Loaded(object? sender, RoutedEventArgs e)
    {
        if (!IsEdit) return;
        InvBox.Text = _eq!.InventoryNumber;
        ComPicker.SelectedDate = _eq.ComDate.ToDateTime(TimeOnly.MinValue);
        WsBox.Text = _eq!.WorkshopId.ToString();
        StatusBox.Text = _eq!.Status;
        if (_eq.OpStart.HasValue)
            OpPicker.SelectedDate = _eq.OpStart.Value.ToDateTime(TimeOnly.MinValue);

        StatusBox.SelectedItem = StatusBox.Items.OfType<ComboBoxItem>().FirstOrDefault(x => x.Content?.ToString() == _eq.Status);
        InvBox.IsEnabled = WsBox.IsEnabled = ComPicker.IsEnabled = false;
    }

    private async void Save_Click(object? sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(InvBox.Text) || string.IsNullOrWhiteSpace(WsBox.Text))
        { 
            ErrText.Text = "Заполните обязательные поля: инвентарный номер и цех";
            return;
        }
        var comDate = DateOnly.FromDateTime(ComPicker.SelectedDate!.Value.Date);
        DateOnly? opStart = OpPicker.SelectedDate.HasValue
            ? DateOnly.FromDateTime(OpPicker.SelectedDate.Value.Date)
            : null;
        
        int ws = int.Parse(WsBox.Text);

        var status = (StatusBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "в работе";
        var req = new EquipmentRequest(InvBox.Text.Trim(), status, ws, comDate, opStart);

        var res = IsEdit
            ? await ApiSvc.PutAsync<object>($"equipment/{_eq!.Id}", req)
            : await ApiSvc.PostAsync<object>("equipment", req);

        if (res.Success) Close(true);
        else ErrText.Text = res.Message;
    }

    private void Cancel_Click(object? sender, RoutedEventArgs e) => Close(false);
}
