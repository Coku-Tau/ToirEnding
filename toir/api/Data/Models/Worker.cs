using System;
using System.Collections.Generic;
using api.Data.Models;

namespace api.Data.Models;

public partial class Worker
{
    public int Id { get; set; }

    public int Role { get; set; }

    public string Email { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string? SecondName { get; set; }

    public bool? IsActive { get; set; }

    public DateOnly? CreatedAt { get; set; }

    public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();

    public virtual ICollection<MaterialWriteoff> MaterialWriteoffs { get; set; } = new List<MaterialWriteoff>();

    public virtual Role RoleNavigation { get; set; } = null!;

    public virtual ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();

    public virtual ICollection<Workshop> Workshops { get; set; } = new List<Workshop>();

    public virtual ICollection<Brigade> Brigades { get; set; } = new List<Brigade>();
}
