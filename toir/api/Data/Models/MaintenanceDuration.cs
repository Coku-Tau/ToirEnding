using System;
using System.Collections.Generic;

namespace ToirApi.Data.Models;

public partial class MaintenanceDuration
{
    public int Id { get; set; }

    public int MaintenanceType { get; set; }

    public int EquipmentType { get; set; }

    public decimal MinDuration { get; set; }

    public decimal MaxDuration { get; set; }

    public virtual EquipmentType EquipmentTypeNavigation { get; set; } = null!;

    public virtual MaintenanceType MaintenanceTypeNavigation { get; set; } = null!;
}
