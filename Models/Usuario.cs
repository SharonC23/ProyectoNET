using System;
using System.Collections.Generic;

namespace LigaA.Models;

public partial class Usuario
{
    public long IdUsuario { get; set; }

    public string? Apellidos { get; set; }

    public string Email { get; set; } = null!;

    public string? Nombres { get; set; }

    public string Password { get; set; } = null!;

    public string? Rol { get; set; }

    public ulong Activo { get; set; }

    public virtual Anfitrion? Anfitrion { get; set; }

    public virtual ICollection<CodigosRegistro> CodigosRegistros { get; set; } = new List<CodigosRegistro>();
}
