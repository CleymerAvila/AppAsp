using System;
using System.Collections.Generic;

namespace AppAsp.Models;

public partial class Venta
{
    public int CodVenta { get; set; }

    public string? CodProd { get; set; }

    public decimal? Precio { get; set; }

    public int? Cantidad { get; set; }

    public virtual Producto? CodProdNavigation { get; set; }
}
