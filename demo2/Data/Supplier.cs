using System;
using System.Collections.Generic;

namespace demo2.Data;

public partial class Supplier
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public int? SupplierTypeId { get; set; }

    public string? Inn { get; set; }

    public int? Rating { get; set; }

    public DateOnly? StartedAt { get; set; }

    public virtual ICollection<MaterialSupplier> MaterialSuppliers { get; set; } = new List<MaterialSupplier>();

    public virtual SupplierType? SupplierType { get; set; }
}
