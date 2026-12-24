using Avalonia.Controls;
using Avalonia.Interactivity;
using Desktop.Services;
using Shared;

namespace Desktop.ModalWindows;

public partial class EquipCardWindow : Window
{
    private readonly int _id;

    public EquipCardWindow(int id)
    {
        InitializeComponent();
        _id = id;
    }

    private async void Window_Loaded(object? sender, RoutedEventArgs e)
    {
        var res = await ApiSvc.GetAsync<EquipmentDetailedResponse>($"equipment/{_id}");
        if (!res.Success || res.Data == null)
        {
            InvNum.Text = res.Message;
            return;
        }

        var i = res.Data.Info;
        Title = $"Карточка оборудования: {i.InventoryNumber}";
        Bread.Text = $"Главная / Оборудование / {i.InventoryNumber}";
        InvNum.Text = $"Инвентарный №: {i.InventoryNumber}";
        Status.Text = $"Статус: {i.Status}";
        Type.Text = $"ID типа оборудования: {i.TypeId}";
        Workshop.Text = $"ID цеха: {i.WorkshopId}";
        ComDate.Text = $"Ввод в эксплуатацию: {i.ComDate}";
        OpStart.Text = $"Ввод в работу: {i.OpStart?.ToString() ?? "не указана"}";

        OrdersGrid.ItemsSource = res.Data.WorkOrders;
        HistoryGrid.ItemsSource = res.Data.Histories;
    }

    private void Close_Click(object? sender, RoutedEventArgs e) => Close();
}
