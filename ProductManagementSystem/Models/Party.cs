using System;
using System.Collections.Generic;

namespace ProductManagementSystem.Models;

public partial class Party
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public DateTime? CreatedDate { get; set; }

    public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();

    public virtual ICollection<PartyProduct> PartyProducts { get; set; } = new List<PartyProduct>();
}
