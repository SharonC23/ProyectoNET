using System;
using System.Collections.Generic;

namespace LigaA.Models;

public partial class Sancione
{
    public long IdSancion { get; set; }

    public DateOnly FechaSancion { get; set; }

    public string? Observacion { get; set; }

    public int? PartidosSuspencion { get; set; }

    public string Tipo { get; set; } = null!;

    public long? IdJugador { get; set; }

    public ulong Activo { get; set; }

    public virtual Jugadore? IdJugadorNavigation { get; set; }
}
