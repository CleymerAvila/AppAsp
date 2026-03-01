using System;
using System.Collections.Generic;

namespace AppAsp.Models;

public partial class Producto
{
    public string CodProd { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public int Existencia { get; set; }

    public virtual ICollection<Venta> Venta { get; set; } = new List<Venta>();
}
