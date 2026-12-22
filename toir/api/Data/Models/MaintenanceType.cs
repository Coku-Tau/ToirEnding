using System;
using System.Collections.Generic;

namespace ToirApi.Data.Models;

public partial class MaintenanceType
{
    public int Id { get; set; }

    public int PeriodicityUnit { get; set; }

    public string Code { get; set; } = null!;

    public string? Name { get; set; }

    public string? Description { get; set; }

    public int? Periodicity { get; set; }

    public bool? ShutdownRequired { get; set; }

    public virtual ICollection<MaintenanceDuration> MaintenanceDurations { get; set; } = new List<MaintenanceDuration>();

    public virtual ICollection<MaintenanceSchedule> MaintenanceSchedules { get; set; } = new List<MaintenanceSchedule>();

    public virtual Unit PeriodicityUnitNavigation { get; set; } = null!;

    public virtual ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();
}
