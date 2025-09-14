using System;
using System.Collections.Generic;

namespace LigaA.Models;

public partial class Anfitrion
{
    public string Cedula { get; set; } = null!;

    public string? Ciudad { get; set; }

    public string? Direccion { get; set; }

    public string TelefonoContacto { get; set; } = null!;

    public long IdUsuario { get; set; }

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;

    public virtual ICollection<Partido> Partidos { get; set; } = new List<Partido>();
}
