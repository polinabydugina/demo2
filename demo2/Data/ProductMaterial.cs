using System;
using System.Collections.Generic;

namespace demo2.Data;

public partial class ProductMaterial
{
    public int Id { get; set; }

    public int IdProduct { get; set; }

    public int IdMaterial { get; set; }

    public int? Quantity { get; set; }

    public virtual Material IdMaterialNavigation { get; set; } = null!;

    public virtual Product IdProductNavigation { get; set; } = null!;
}
