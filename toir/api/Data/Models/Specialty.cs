using System;
using System.Collections.Generic;

namespace ToirApi.Data.Models;

public partial class Specialty
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Brigade> Brigades { get; set; } = new List<Brigade>();
}
