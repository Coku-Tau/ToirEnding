using System;
using System.Collections.Generic;

namespace ToirApi.Data.Models;

public partial class MaintenanceSchedule
{
    public int Id { get; set; }

    public int MaintenanceType { get; set; }

    public int Equipment { get; set; }

    public int? Brigade { get; set; }

    public int? WorkOrder { get; set; }

    public string? Status { get; set; }

    public DateOnly PlannedDate { get; set; }

    public virtual Brigade? BrigadeNavigation { get; set; }

    public virtual Equipment EquipmentNavigation { get; set; } = null!;

    public virtual MaintenanceType MaintenanceTypeNavigation { get; set; } = null!;

    public virtual WorkOrder? WorkOrderNavigation { get; set; }
}
