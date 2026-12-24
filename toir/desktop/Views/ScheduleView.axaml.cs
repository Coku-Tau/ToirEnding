using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using desktop;
using Desktop.ModalWindows;
using Desktop.Services;
using Shared;

namespace Desktop.Views;

public partial class ScheduleView : UserControl
{
    private MainWindow? Owner => TopLevel.GetTopLevel(this) as MainWindow;
    private List<ScheduleResponse> _records = [];
    private DateOnly? _selectedDate;
    public ScheduleView()
    {
        InitializeComponent();
        Loaded += ScheduleView_Loaded;
    }
   
    private async void ScheduleView_Loaded(object? sender, RoutedEventArgs e)
    {
        await LoadData();
    }

    private async Task LoadData()
    {
        var res = await ApiSvc.GetAsync<List<ScheduleResponse>> ("schedule");
        if (res.Success && res.Data != null)
        {
            _records = res.Data;
            ApplyFilter();
        }
    }

    private void ApplyFilter()
    {
        var q = _records.AsEnumerable();
        if(_selectedDate.HasValue) q = q.Where(x => x.PlannedDate == _selectedDate.Value);
        
        if (StatusFilter.SelectedIndex > 0 && StatusFilter.SelectedItem is ComboBoxItem f)
            q = q.Where(x => x.Status == f.Content?.ToString());

        if (!string.IsNullOrWhiteSpace(SearchBox.Text))
            q = q.Where(x => x.EquipmentId.ToString() == SearchBox.Text);
        
        ScheduleGrid.ItemsSource = q.ToList();
    }
    private void ScheduleGrid_LoadingRow(object? sender, DataGridRowEventArgs e)
    {
        if (e.Row.DataContext is not ScheduleResponse s) return;
        var today = DateOnly.FromDateTime(DateTime.Today);
        if (s.PlannedDate < today && s.Status != "выполнено")
            e.Row.Background = new SolidColorBrush(Color.FromArgb(100, 255, 0, 0));
        else if (s.PlannedDate <= today.AddDays(3) && s.Status != "выполнено")
            e.Row.Background = new SolidColorBrush(Color.FromArgb(100, 255, 255, 0));
        else
            e.Row.Background = Brushes.Transparent;
    }
    private async void CreateOrder_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { DataContext: ScheduleResponse item})
        {
            var res = await ApiSvc.PostAsync<CreatedResponse>($"schedule/{item.Id}/create-order", new { });
            Owner?.ShowToast(res.Success ? $"Заявка создана с id: {res.Data?.Id}" : res.Message, !res.Success);
            await LoadData();
        }
    }
    private async void CreateSchedule_Click(object? sender, RoutedEventArgs e) 
    {
        if (Owner == null) return;
        if (await new ScheduleCreateWindow().ShowDialog<bool>(Owner))
        {
            Owner.ShowToast("Запись добавлена");
            await LoadData();
        }
    } 

    private void Calendar_Changed(object? sender, SelectionChangedEventArgs e)
    {
        _selectedDate = ToCalendar.SelectedDate.HasValue 
            ? DateOnly.FromDateTime(ToCalendar.SelectedDate.Value) : null;
    }

    private void Today_Click(object? sender, RoutedEventArgs e)
    {
      ToCalendar.SelectedDate = DateTime.Today;
    }

    private void ResetDate_Click(object? sender, RoutedEventArgs e)
    {
        ToCalendar.SelectedDate = null;
        _selectedDate = null;
        ApplyFilter();
    }

    private void Search_Click(object? sender, RoutedEventArgs e)
    {
        ApplyFilter();
    }
}