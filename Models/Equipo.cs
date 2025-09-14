using System;
using System.Collections.Generic;

namespace LigaA.Models;

public partial class Equipo
{
    public long IdEquipo { get; set; }

    public string Ciudad { get; set; } = null!;

    public DateOnly? FechaFuncacion { get; set; }

    public string? LogoUrl { get; set; }

    public string Nombre { get; set; } = null!;

    public ulong Activo { get; set; }

    public virtual ICollection<Jugadore> Jugadores { get; set; } = new List<Jugadore>();

    public virtual ICollection<Partido> PartidoIdEquipoANavigations { get; set; } = new List<Partido>();

    public virtual ICollection<Partido> PartidoIdEquipoBNavigations { get; set; } = new List<Partido>();
}
