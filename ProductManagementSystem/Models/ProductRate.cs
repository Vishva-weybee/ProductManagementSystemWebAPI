using System;
using System.Collections.Generic;

namespace ProductManagementSystem.Models;

public partial class ProductRate
{
    public int Id { get; set; }

    public int? ProductId { get; set; }

    public decimal Rate { get; set; }

    public DateTime? EffectiveDate { get; set; }

    public virtual Product? Product { get; set; }
}
