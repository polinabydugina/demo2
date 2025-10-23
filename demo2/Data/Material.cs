using System;
using System.Collections.Generic;

namespace demo2.Data;

public partial class Material
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public int? MaterialTypeId { get; set; }

    public decimal? CostPerUnit { get; set; }

    public decimal? StockQty { get; set; }

    public decimal? MinQty { get; set; }

    public int? QtyInPack { get; set; }

    public int? PcsTypeId { get; set; }

    public virtual ICollection<MaterialSupplier> MaterialSuppliers { get; set; } = new List<MaterialSupplier>();

    public virtual MaterialType? MaterialType { get; set; }

    public virtual PcsType? PcsType { get; set; }

    public virtual ICollection<ProductMaterial> ProductMaterials { get; set; } = new List<ProductMaterial>();
}
