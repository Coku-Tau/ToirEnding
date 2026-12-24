using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Desktop.Services;
using Shared;

namespace Desktop.Views;

public partial class BrigadesView : UserControl
{
    public BrigadesView()
    {
        InitializeComponent();
        Loaded += MaterialView_Loaded;
    }

    public async void MaterialView_Loaded(object sender, RoutedEventArgs e)
    {
        await LoadData();
    }

    private async Task LoadData()
    {
        var records = await ApiSvc.GetAsync<List<BrigadeResponse>>("brigades");
        if (records.Data is not null) 
            BrigadesGrid.ItemsSource = records.Data;
    }
}