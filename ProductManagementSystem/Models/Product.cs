using System;
using System.Collections.Generic;

namespace ProductManagementSystem.Models;

public partial class Product
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<InvoiceLine> InvoiceLines { get; set; } = new List<InvoiceLine>();

    public virtual ICollection<PartyProduct> PartyProducts { get; set; } = new List<PartyProduct>();

    public virtual ICollection<ProductRate> ProductRates { get; set; } = new List<ProductRate>();
}
