using System;
using System.Collections.Generic;

namespace ToirApi.Data.Models;

public partial class Supplier
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Equipment> Equipment { get; set; } = new List<Equipment>();

    public virtual ICollection<Material> Materials { get; set; } = new List<Material>();
}
