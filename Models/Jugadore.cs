using System;
using System.Collections.Generic;

namespace LigaA.Models;

public partial class Jugadore
{
    public long IdJugador { get; set; }

    public int? Dorsal { get; set; }

    public DateOnly? FechaNacimiento { get; set; }

    public string? Nombre { get; set; }

    public string? Posicion { get; set; }

    public long? IdEquipo { get; set; }

    public ulong Activo { get; set; }

    public virtual Equipo? IdEquipoNavigation { get; set; }

    public virtual ICollection<Sancione> Sanciones { get; set; } = new List<Sancione>();
}
