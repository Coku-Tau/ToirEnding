using System;
using System.Collections.Generic;

namespace ToirApi.Data.Models;

public partial class Brigade
{
    public int Id { get; set; }

    public int Specialty { get; set; }

    public int Workshop { get; set; }

    public string Name { get; set; } = null!;

    public string Code { get; set; } = null!;

    public virtual ICollection<MaintenanceSchedule> MaintenanceSchedules { get; set; } = new List<MaintenanceSchedule>();

    public virtual Specialty SpecialtyNavigation { get; set; } = null!;

    public virtual ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();

    public virtual Workshop WorkshopNavigation { get; set; } = null!;

    public virtual ICollection<Worker> Workers { get; set; } = new List<Worker>();
}
