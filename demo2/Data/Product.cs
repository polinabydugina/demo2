using System;
using System.Collections.Generic;
using System.Linq;

namespace demo2.Data;

public partial class Product
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int ProductTypeId { get; set; }

    public decimal Width { get; set; }

    public virtual ICollection<ProductMaterial> ProductMaterials { get; set; } = new List<ProductMaterial>();

    public virtual ProductType ProductType { get; set; } = null!;
  
}
