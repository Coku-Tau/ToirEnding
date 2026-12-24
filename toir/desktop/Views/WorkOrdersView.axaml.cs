using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using desktop;
using Desktop.ModalWindows;
using Desktop.Services;
using Shared;

namespace Desktop.Views;

public partial class WorkOrdersView : UserControl
{
    private int _page = 1, _pageSize = 2;
    private bool _hasNext;
    private MainWindow? Owner => TopLevel.GetTopLevel(this) as MainWindow;
    public WorkOrdersView()
    {
        InitializeComponent();
        Loaded += WorkOrdersView_Loaded;
    }
    private async void WorkOrdersView_Loaded(object? sender, RoutedEventArgs e)
    {
        await LoadData();
    }

    private async Task LoadData()
    {
        var query = new List<string> { $"page={_page}", $"pageSize={_pageSize}" };

        if (StatusFilter.SelectedIndex > 0 && StatusFilter.SelectedItem is ComboBoxItem st && st.Content != null)
            query.Add($"status={Uri.EscapeDataString(st.Content.ToString()!)}");

        if (PriorityFilter.SelectedIndex > 0 && PriorityFilter.SelectedItem is ComboBoxItem pr && pr.Content != null)
            query.Add($"priority={Uri.EscapeDataString(pr.Content.ToString()!)}");

        if (StartDatePicker.SelectedDate.HasValue)
            query.Add($"startDate={DateOnly.FromDateTime(StartDatePicker.SelectedDate.Value.Date):yyyy-MM-dd}");

        if (EndDatePicker.SelectedDate.HasValue)
            query.Add($"endDate={DateOnly.FromDateTime(EndDatePicker.SelectedDate.Value.Date):yyyy-MM-dd}");

        var res = await ApiSvc.GetAsync<List<WorkOrderResponse>>($"work-orders?{string.Join("&", query)}");
        if (!res.Success || res.Data == null) return;

        if (res.Data.Count == 0 && _page > 1)
        {
            _page--;
            _hasNext = false;
            PageInf.Text = $"Стр. {_page}";
            return;
        }

        _hasNext = res.Data.Count == _pageSize;
        OrdersGrid.ItemsSource = res.Data;
        PageInf.Text = $"Стр. {_page}";
    }
    private async void Add_Click(object? sender, RoutedEventArgs e)
    {
        if (Owner == null) return;
        if (await new OrderCreateWindow().ShowDialog<bool>(Owner))
        {
            Owner.ShowToast("Заявка создана");
            await LoadData();
        }
    }

    private async void OrdersGrid_DoubleTapped(object? sender, TappedEventArgs e)
    {
        if (Owner == null || OrdersGrid.SelectedItem is not WorkOrderResponse order) return;
        if (await new OrderCardWindow(order.Id).ShowDialog<bool>(Owner))
        {
            Owner.ShowToast("Статус заявки обновлён");
            await LoadData();
        }
    }

    private async void FilterBtn_Click(object? sender, RoutedEventArgs e) { _page = 1; await LoadData(); }

    private async void Reset_Click(object? sender, RoutedEventArgs e)
    {
        StatusFilter.SelectedIndex = 0;
        PriorityFilter.SelectedIndex = 0;
        StartDatePicker.SelectedDate = null;
        EndDatePicker.SelectedDate = null;
        _page = 1;
        await LoadData();
    }

    private async void PageSize_Changed(object? sender, SelectionChangedEventArgs e)
    {
        if (PageSizeBox?.SelectedItem is ComboBoxItem ci && int.TryParse(ci.Content?.ToString(), out var size))
        {
            _pageSize = size;
            _page = 1;
            await LoadData();
        }
    }

    private async void PrevPage_Click(object? sender, RoutedEventArgs e) { if (_page > 1) { _page--; await LoadData(); } }
    private async void NextPage_Click(object? sender, RoutedEventArgs e) { if (_hasNext) { _page++; await LoadData(); } }
}