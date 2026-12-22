using System;
using System.Collections.Generic;

namespace ToirApi.Data.Models;

public partial class Unit
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<EquipmentType> EquipmentTypes { get; set; } = new List<EquipmentType>();

    public virtual ICollection<MaintenanceType> MaintenanceTypes { get; set; } = new List<MaintenanceType>();

    public virtual ICollection<Material> Materials { get; set; } = new List<Material>();
}
