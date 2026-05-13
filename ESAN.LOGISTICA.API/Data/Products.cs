using System;
using System.Collections.Generic;

namespace ESAN.LOGISTICA.API.Data;

public partial class Products
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public decimal UnitPrice { get; set; }

    public int Stock { get; set; }

    public int CategoryId { get; set; }
}
