using System;
using System.Collections.Generic;

namespace demo2.Data;

public partial class SupplierType
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<Supplier> Suppliers { get; set; } = new List<Supplier>();
}
