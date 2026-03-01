using System;
using System.Collections.Generic;

namespace AppAsp.Models;

public partial class Historial
{
    public DateOnly? Fecha { get; set; }

    public string? Descripcion { get; set; }

    public string? Usuario { get; set; }
}
