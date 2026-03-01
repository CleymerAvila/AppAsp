using System;
using System.Collections.Generic;

namespace AppAsp.Models;

public partial class Usuario
{
    public int UsuarioId { get; set; }

    public string Email { get; set; } = null!;

    public string Clave { get; set; } = null!;
}
