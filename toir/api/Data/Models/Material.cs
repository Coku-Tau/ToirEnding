using System;
using System.Collections.Generic;

namespace ToirApi.Data.Models;

public partial class Material
{
    public int Id { get; set; }

    public int Unit { get; set; }

    public int Supplier { get; set; }

    public string Code { get; set; } = null!;

    public string? Name { get; set; }

    public decimal? CurrentQuantity { get; set; }

    public decimal? MinQuantity { get; set; }

    public string? Location { get; set; }

    public decimal? Price { get; set; }

    public virtual ICollection<MaterialWriteoff> MaterialWriteoffs { get; set; } = new List<MaterialWriteoff>();

    public virtual Supplier SupplierNavigation { get; set; } = null!;

    public virtual Unit UnitNavigation { get; set; } = null!;
}
