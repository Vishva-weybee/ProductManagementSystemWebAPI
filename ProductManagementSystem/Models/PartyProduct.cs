using System;
using System.Collections.Generic;

namespace ProductManagementSystem.Models;

public partial class PartyProduct
{
    public int Id { get; set; }

    public int? PartyId { get; set; }

    public int? ProductId { get; set; }

    public DateTime? AssignedDate { get; set; }

    public virtual Party? Party { get; set; }

    public virtual Product? Product { get; set; }
}
