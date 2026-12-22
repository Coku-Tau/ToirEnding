using System;
using System.Collections.Generic;

namespace ToirApi.Data.Models;

public partial class EquipmentType
{
    public int Id { get; set; }

    public int WarrantyUnit { get; set; }

    public string Name { get; set; } = null!;

    public string Model { get; set; } = null!;

    public int Warranty { get; set; }

    public virtual ICollection<Equipment> Equipment { get; set; } = new List<Equipment>();

    public virtual ICollection<MaintenanceDuration> MaintenanceDurations { get; set; } = new List<MaintenanceDuration>();

    public virtual Unit WarrantyUnitNavigation { get; set; } = null!;
}
