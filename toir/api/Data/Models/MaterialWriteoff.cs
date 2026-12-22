using System;
using System.Collections.Generic;

namespace ToirApi.Data.Models;

public partial class MaterialWriteoff
{
    public int Id { get; set; }

    public int Material { get; set; }

    public int WorkOrder { get; set; }

    public int? CreatedBy { get; set; }

    public decimal Quantity { get; set; }

    public decimal Price { get; set; }

    public DateOnly? CreatedAt { get; set; }

    public virtual Worker? CreatedByNavigation { get; set; }

    public virtual Material MaterialNavigation { get; set; } = null!;

    public virtual WorkOrder WorkOrderNavigation { get; set; } = null!;
}
