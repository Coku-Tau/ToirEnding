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

public partial class EquipmentView : UserControl
{
    private MainWindow? Owner => TopLevel.GetTopLevel(this) as MainWindow;
    private int _page = 1, _pageSize = 2;
    private bool _hasNext;
    public EquipmentView()
    {
        InitializeComponent();
        Loaded += EquipmentView_Loaded;
    }

    private async void EquipmentView_Loaded(object? sender, RoutedEventArgs e)
    {
        await LoadData();
    }
    private async Task LoadData()
    {
        var query = new List<string> { $"page={_page}", $"pageSize={_pageSize}" };

        if (Filter.SelectedIndex > 0 && Filter.SelectedItem is ComboBoxItem ci)
        {
            var status = ci.Content?.ToString();
            query.Add($"status={status}");
        }

        if (!string.IsNullOrEmpty(SearchBox.Text)) query.Add($"search={SearchBox.Text.Trim()}");

        var result = await ApiSvc.GetAsync<List<EquipmentResponse>>($"equipment?{string.Join("&", query)}");

        if (!result.Success || result.Data is null) return;

        if (result.Data.Count == 0 && _page > 1)
        {
            _page--;
            _hasNext = false;
            PageInf.Text = $"Стр. {_page}";
            return;
        }
        _hasNext = result.Data.Count == _pageSize;
        EqGrid.ItemsSource = result.Data;
        PageInf.Text = $"Стр. {_page}";
    }
    private async void Filter_Click(object? sender, RoutedEventArgs e)
    {
        _page = 1;
        await LoadData();
    }

    private async void Add_Click(object? sender, RoutedEventArgs e) 
    {
        if (Owner == null) return;
        if (await new EquipEditWindow().ShowDialog<bool>(Owner))
        {
            Owner.ShowToast("Оборудование добавлено");
            await LoadData();
        }
    } 

    private async void Edit_Click(object? sender, RoutedEventArgs e)
    {
        if (Owner == null || sender is not Button { DataContext: EquipmentResponse eq }) return;
        if (await new EquipEditWindow(eq).ShowDialog<bool>(Owner))
        {
            Owner.ShowToast("Оборудование обновлено");
            await LoadData();
        }
    }
    
    private async void Delete_Click(object? sender, RoutedEventArgs e)
    {
        if (Owner == null || sender is not Button { DataContext: EquipmentResponse eq }) return;
        if (!await new ConfirmWindow("Удалить оборудование?").ShowDialog<bool>(Owner)) return;

        var res = await ApiSvc.DeleteAsync<object>($"equipment/{eq.Id}");
        var msg = res.ErrorCode == "CONFLICT" ? "Есть связанные заявки" : res.Message;

        Owner.ShowToast(res.Success ? "Удалено" : msg, !res.Success);
        if (res.Success) await LoadData();
    }
    private async void Grid_DTap(object? sender, TappedEventArgs e)
    {
        if (Owner == null || EqGrid.SelectedItem is not EquipmentResponse eq) return;
        await new EquipCardWindow(eq.Id).ShowDialog(Owner);
    }

    private async void Filter_Changed(object? sender, EventArgs e) { _page = 1; await LoadData(); }
    private async void Reset_Click(object? sender, RoutedEventArgs e) 
    { 
        SearchBox.Text = ""; 
        Filter.SelectedIndex = 0; 
        _page = 1; 
        await LoadData(); 
    }
    private async void PageSize_Chng(object? sender, SelectionChangedEventArgs e)
    {
        if (PageSize?.SelectedItem is ComboBoxItem ci && int.TryParse(ci.Content?.ToString(), out var size))
        {
            _pageSize = size;
            _page = 1;
            await LoadData();
        }
    }
    private async void Back_Clk(object? sender, RoutedEventArgs e) 
    { 
        if (_page > 1) 
        { 
            _page--; 
            await LoadData(); 
        } 
    }
    private async void Next_Clk(object? sender, RoutedEventArgs e) 
    { 
        if (_hasNext) 
        { 
            _page++; 
            await LoadData(); 
        } 
    }
}