using System;
using System.Collections.Generic;

namespace ToirApi.Data.Models;

public partial class WorkOrder
{
    public int Id { get; set; }

    public int MaintenanceType { get; set; }

    public int Equipment { get; set; }

    public int? CreatedBy { get; set; }

    public int? Workshop { get; set; }

    public int? Brigade { get; set; }

    public string? Code { get; set; }

    public string? Type { get; set; }

    public string? Priority { get; set; }

    public string? Description { get; set; }

    public string? Reason { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateOnly PlannedStart { get; set; }

    public DateOnly PlannedEnd { get; set; }

    public DateTime? ActualStart { get; set; }

    public DateTime? ActualEnd { get; set; }

    public decimal? DowntimeHours { get; set; }

    public string? Report { get; set; }

    public virtual Brigade? BrigadeNavigation { get; set; }

    public virtual Worker? CreatedByNavigation { get; set; }

    public virtual Equipment EquipmentNavigation { get; set; } = null!;

    public virtual ICollection<MaintenanceSchedule> MaintenanceSchedules { get; set; } = new List<MaintenanceSchedule>();

    public virtual MaintenanceType MaintenanceTypeNavigation { get; set; } = null!;

    public virtual ICollection<MaterialWriteoff> MaterialWriteoffs { get; set; } = new List<MaterialWriteoff>();

    public virtual Workshop? WorkshopNavigation { get; set; }
}
