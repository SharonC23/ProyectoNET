using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace LigaA.Models;

public partial class Partido
{
    public long IdPartido { get; set; }

    public string? Estado { get; set; }

    public DateOnly Fecha { get; set; }

    public TimeOnly Hora { get; set; }

    public string? Lugar { get; set; }

    public int? ResultadoLocal { get; set; }

    public int? ResultadoVisitante { get; set; }

    public long? IdAnfitrion { get; set; }

    public long? IdEquipoA { get; set; }
    
    public long? IdEquipoB { get; set; }

    public ulong Activo { get; set; }

    public virtual Anfitrion? IdAnfitrionNavigation { get; set; }

    public virtual Equipo? IdEquipoANavigation { get; set; }

    public virtual Equipo? IdEquipoBNavigation { get; set; }
}
