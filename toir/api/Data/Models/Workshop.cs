using System;
using System.Collections.Generic;

namespace ToirApi.Data.Models;

public partial class Workshop
{
    public int Id { get; set; }

    public int Master { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Brigade> Brigades { get; set; } = new List<Brigade>();

    public virtual ICollection<Equipment> Equipment { get; set; } = new List<Equipment>();

    public virtual Worker MasterNavigation { get; set; } = null!;

    public virtual ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();
}
