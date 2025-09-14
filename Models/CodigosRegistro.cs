using System;
using System.Collections.Generic;

namespace LigaA.Models;

public partial class CodigosRegistro
{
    public long IdCodigo { get; set; }

    public string? Codigo { get; set; }

    public long? IdUsuario { get; set; }

    public bool Usado { get; set; }

    // 🔗 Relación con Usuario
    public virtual Usuario? IdUsuarioNavigation { get; set; }
}
