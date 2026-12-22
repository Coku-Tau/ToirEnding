using System;
using System.Collections.Generic;

namespace ToirApi.Data.Models;

public partial class Equipment
{
    public int Id { get; set; }

    public int? Type { get; set; }

    public int Workshop { get; set; }

    public int? Supplier { get; set; }

    public string InventoryNum { get; set; } = null!;

    public string? SerialNum { get; set; }

    public string Status { get; set; } = null!;

    public string? TechPass { get; set; }

    public DateOnly Commission { get; set; }

    public DateOnly? OperationStart { get; set; }

    public DateOnly? Decommission { get; set; }

    public virtual ICollection<MaintenanceSchedule> MaintenanceSchedules { get; set; } = new List<MaintenanceSchedule>();

    public virtual Supplier? SupplierNavigation { get; set; }

    public virtual EquipmentType? TypeNavigation { get; set; }

    public virtual ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();

    public virtual Workshop WorkshopNavigation { get; set; } = null!;
}
