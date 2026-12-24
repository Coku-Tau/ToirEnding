using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Desktop.Services;
using Shared;

namespace Desktop.ModalWindows;

public partial class OrderCardWindow : Window
{
    private readonly int _orderId;
    private bool _changed;
    private readonly List<MaterialRequest> _materials = [];

    public OrderCardWindow(int orderId)
    {
        InitializeComponent();
        _orderId = orderId;
    }

    private async void Window_Loaded(object? sender, RoutedEventArgs e)
    {
        await LoadCard();
    }

    private async Task LoadCard()
    {
        ErrText.Text = "";
        var res = await ApiSvc.GetAsync<WorkOrderDetailedResponse>($"work-orders/{_orderId}");
        if (!res.Success || res.Data == null)
        {
            TitleText.Text = "Ошибка загрузки заявки";
            return;
        }

        var i = res.Data.Info;
        Title = $"Заявка №{i.Id}";
        TitleText.Text = $"Заявка №{i.Code} (Оборудование ID: {i.EquipmentId}, Цех №{i.WorkshopId})";
        StatusText.Text = $"Статус: {i.Status}";
        PriorityText.Text = $"Приоритет: {i.Priority}";
        DatesText.Text = $"План: с {i.PlannedStart} по {i.PlannedEnd}";

        HistoryGrid.ItemsSource = res.Data.Statuses;
        WriteoffsGrid.ItemsSource = res.Data.Materials;
    }

    private async void AssignBrigade_Click(object? sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(BrigadeBox.Text))
        {
            ErrText.Text = "Введите id бригады";
            return;
        }
        var br = int.Parse(BrigadeBox.Text);
        var res = await ApiSvc.PostAsync<object>($"work-orders/{_orderId}?brigadeId={br}", new { });
        if (res.Success)
        {
            _changed = true;
            await LoadCard();
        }
        else
        {
            ErrText.Text = res.ErrorCode == "CONFLICT"
                ? "Бригада занята на другой заявке в этот период"
                : "Не удалось назначить бригаду";
        }
    }

    private void AddMaterial_Click(object? sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(MatBox.Text) || !decimal.TryParse(QtyBox.Text, out var qty) || qty <= 0)
        {
            ErrText.Text = "Введите id материала и корректное количество";
            return;
        }
        var mat = int.Parse(MatBox.Text);
        _materials.Add(new MaterialRequest(mat, qty));
        DraftMatGrid.ItemsSource = null;
        DraftMatGrid.ItemsSource = _materials;
        QtyBox.Text = "";
        ErrText.Text = "";
    }

    private async void CompleteOrder_Click(object? sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(ReportBox.Text))
        {
            ErrText.Text = "Заполните отчёт о выполненных работах";
            return;
        }

        var items = _materials.Select(x => new MaterialRequest(x.MaterialId, x.Quantity)).ToList();
        var req = new WorkOrderCompleteRequest(items, ReportBox.Text.Trim());

        var res = await ApiSvc.PostAsync<object>($"work-orders/{_orderId}/complete", req);
        if (res.Success)
        {
            _changed = true;
            _materials.Clear();
            DraftMatGrid.ItemsSource = null;
            await LoadCard();
        }
        else
        {
            ErrText.Text = "Ошибка выполнения: проверьте остатки материалов на складе";
        }
    }

    private async void CloseOrder_Click(object? sender, RoutedEventArgs e)
    {
        var res = await ApiSvc.PostAsync<object>($"work-orders/{_orderId}/close", new { });
        if (res.Success)
        {
            _changed = true;
            await LoadCard();
        }
        else
        {
            ErrText.Text = "Не удалось закрыть заявку";
        }
    }

    private void Exit_Click(object? sender, RoutedEventArgs e) => Close(_changed);
}
