using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Desktop.Services;
using Shared;

namespace Desktop.Views;

public partial class MaterialView : UserControl
{
    private List<MaterialResponse> _all = [];

    public MaterialView()
    {
        InitializeComponent();
        LocationFilter.SelectedIndex = 0;
        Loaded += MaterialView_Loaded;
    }

    private async void MaterialView_Loaded(object? sender, RoutedEventArgs e)
    {
        await LoadData();
    }

    private async Task LoadData()
    {
        var records = await ApiSvc.GetAsync<List<MaterialResponse>>("materials");
        if (records.Success && records.Data is not null)
        {
            _all = records.Data;
            MaterialsGrid.ItemsSource = _all;
        }
    }

    private void ApplyFilter()
    {

        var q = _all.AsEnumerable();

        if (LocationFilter.SelectedIndex > 0 && LocationFilter.SelectedItem is ComboBoxItem ci)
        {
            var selectedLoc = ci.Content?.ToString();
            q = q.Where(x => string.Equals(x.Location, selectedLoc, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(SearchBox.Text))
            q = q.Where(x => x.Name.Contains(SearchBox.Text.Trim(), StringComparison.OrdinalIgnoreCase));

        MaterialsGrid.ItemsSource = q.ToList();
    }

    private void SearchBox_TextChanged(object? sender, TextChangedEventArgs e) => ApplyFilter();

    private void LocationFilter_SelectionChanged(object? sender, SelectionChangedEventArgs e) => ApplyFilter();
}