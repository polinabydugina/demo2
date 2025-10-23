using System;
using System.Collections.Generic;

namespace demo2.Data;

public partial class PcsType
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<Material> Materials { get; set; } = new List<Material>();
}
