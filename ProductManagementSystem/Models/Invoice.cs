using System;
using System.Collections.Generic;

namespace ProductManagementSystem.Models;

public partial class Invoice
{
    public int Id { get; set; }

    public int? PartyId { get; set; }

    public DateTime? InvoiceDate { get; set; }

    public decimal? TotalAmount { get; set; }

    public virtual ICollection<InvoiceLine> InvoiceLines { get; set; } = new List<InvoiceLine>();

    public virtual Party? Party { get; set; }
}
