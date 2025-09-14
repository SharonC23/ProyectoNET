using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace LigaA.Models;

public partial class LigaamateurContext : DbContext
{
    public LigaamateurContext()
    {
    }

    public LigaamateurContext(DbContextOptions<LigaamateurContext> options)
        : base(options)
    {
        }


    public virtual DbSet<Anfitrion> Anfitrions { get; set; }

    public virtual DbSet<CodigosRegistro> CodigosRegistros { get; set; }

    public virtual DbSet<Equipo> Equipos { get; set; }

    public virtual DbSet<Jugadore> Jugadores { get; set; }

    public virtual DbSet<Partido> Partidos { get; set; }

    public virtual DbSet<Sancione> Sanciones { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=localhost;port=3306;database=ligaamateur;user=root", Microsoft.EntityFrameworkCore.ServerVersion.Parse("10.4.32-mariadb"));



    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Partido>(entity =>
{
    entity.HasKey(e => e.IdPartido);

    entity.HasOne(d => d.IdEquipoANavigation)
          .WithMany()
          .HasForeignKey(d => d.IdEquipoA)
          .OnDelete(DeleteBehavior.ClientSetNull)
          .HasConstraintName("FK_Partido_EquipoA");

    entity.HasOne(d => d.IdEquipoBNavigation)
          .WithMany()
          .HasForeignKey(d => d.IdEquipoB)
          .OnDelete(DeleteBehavior.ClientSetNull)
          .HasConstraintName("FK_Partido_EquipoB");

    entity.HasOne(d => d.IdAnfitrionNavigation)
          .WithMany(p => p.Partidos) // si Anfitrión tiene colección
          .HasForeignKey(d => d.IdAnfitrion);
});
        modelBuilder
            .UseCollation("utf8mb4_general_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Anfitrion>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PRIMARY");

            entity.ToTable("anfitrion");

            entity.Property(e => e.IdUsuario)
                .ValueGeneratedNever()
                .HasColumnType("bigint(20)")
                .HasColumnName("id_usuario");
            entity.Property(e => e.Cedula)
                .HasMaxLength(255)
                .HasColumnName("cedula");
            entity.Property(e => e.Ciudad)
                .HasMaxLength(255)
                .HasColumnName("ciudad");
            entity.Property(e => e.Direccion)
                .HasMaxLength(255)
                .HasColumnName("direccion");
            entity.Property(e => e.TelefonoContacto)
                .HasMaxLength(255)
                .HasColumnName("telefono_contacto");

            entity.HasOne(d => d.IdUsuarioNavigation).WithOne(p => p.Anfitrion)
                .HasForeignKey<Anfitrion>(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FKhj95q00ao7mfwfb8eqg47f0r");
        });

        modelBuilder.Entity<CodigosRegistro>(entity =>
        {
            entity.HasKey(e => e.IdCodigo).HasName("PRIMARY");

            entity.ToTable("codigos_registros");

            entity.HasIndex(e => e.IdUsuario, "FK3ct8jmwhuxffj0u73gmgvjafp");

            entity.Property(e => e.IdCodigo)
                .HasColumnType("bigint(20)")
                .HasColumnName("id_codigo");
            entity.Property(e => e.Codigo)
                .HasMaxLength(255)
                .HasColumnName("codigo");
            entity.Property(e => e.IdUsuario)
                .HasColumnType("bigint(20)")
                .HasColumnName("id_usuario");
            entity.Property(e => e.Usado)
                .HasColumnType("bit(1)")
                .HasColumnName("usado");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.CodigosRegistros)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("FK3ct8jmwhuxffj0u73gmgvjafp");
        });

        modelBuilder.Entity<Equipo>(entity =>
        {
            entity.HasKey(e => e.IdEquipo).HasName("PRIMARY");

            entity.ToTable("equipos");

            entity.Property(e => e.IdEquipo)
                .HasColumnType("bigint(20)")
                .HasColumnName("id_equipo");
            entity.Property(e => e.Activo)
                .HasColumnType("bit(1)")
                .HasColumnName("activo");
            entity.Property(e => e.Ciudad)
                .HasMaxLength(255)
                .HasColumnName("ciudad");
            entity.Property(e => e.FechaFuncacion).HasColumnName("fecha_funcacion");
            entity.Property(e => e.LogoUrl)
                .HasMaxLength(255)
                .HasColumnName("logo_url");
            entity.Property(e => e.Nombre)
                .HasMaxLength(255)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Jugadore>(entity =>
        {
            entity.HasKey(e => e.IdJugador).HasName("PRIMARY");

            entity.ToTable("jugadores");

            entity.HasIndex(e => e.IdEquipo, "FK8eehhgempb770p3sl9egdhyan");

            entity.Property(e => e.IdJugador)
                .HasColumnType("bigint(20)")
                .HasColumnName("id_jugador");
            entity.Property(e => e.Activo)
                .HasColumnType("bit(1)")
                .HasColumnName("activo");
            entity.Property(e => e.Dorsal)
                .HasColumnType("int(11)")
                .HasColumnName("dorsal");
            entity.Property(e => e.FechaNacimiento).HasColumnName("fecha_nacimiento");
            entity.Property(e => e.IdEquipo)
                .HasColumnType("bigint(20)")
                .HasColumnName("id_equipo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(255)
                .HasColumnName("nombre");
            entity.Property(e => e.Posicion)
                .HasMaxLength(255)
                .HasColumnName("posicion");

            entity.HasOne(d => d.IdEquipoNavigation).WithMany(p => p.Jugadores)
                .HasForeignKey(d => d.IdEquipo)
                .HasConstraintName("FK8eehhgempb770p3sl9egdhyan");
        });

        modelBuilder.Entity<Partido>(entity =>
        {
            entity.HasKey(e => e.IdPartido).HasName("PRIMARY");

            entity.ToTable("partidos");

            entity.HasIndex(e => e.IdEquipoB, "FK1r92fwbcnpj98vj9lvn6imonf");

            entity.HasIndex(e => e.IdAnfitrion, "FKg1ljml13tp150rdjqmgdrfuf0");

            entity.HasIndex(e => e.IdEquipoA, "FKjj74vtfepi94boow37l9xe3qk");

            entity.Property(e => e.IdPartido)
                .HasColumnType("bigint(20)")
                .HasColumnName("id_partido");
            entity.Property(e => e.Activo)
                .HasColumnType("bit(1)")
                .HasColumnName("activo");
            entity.Property(e => e.Estado)
                .HasMaxLength(255)
                .HasColumnName("estado");
            entity.Property(e => e.Fecha).HasColumnName("fecha");
            entity.Property(e => e.Hora)
                .HasMaxLength(6)
                .HasColumnName("hora");
            entity.Property(e => e.IdAnfitrion)
                .HasColumnType("bigint(20)")
                .HasColumnName("id_anfitrion");
            entity.Property(e => e.IdEquipoA)
                .HasColumnType("bigint(20)")
                .HasColumnName("id_equipo_a");
            entity.Property(e => e.IdEquipoB)
                .HasColumnType("bigint(20)")
                .HasColumnName("id_equipo_b");
            entity.Property(e => e.Lugar)
                .HasMaxLength(255)
                .HasColumnName("lugar");
            entity.Property(e => e.ResultadoLocal)
                .HasColumnType("int(11)")
                .HasColumnName("resultado_local");
            entity.Property(e => e.ResultadoVisitante)
                .HasColumnType("int(11)")
                .HasColumnName("resultado_visitante");

            entity.HasOne(d => d.IdAnfitrionNavigation).WithMany(p => p.Partidos)
                .HasForeignKey(d => d.IdAnfitrion)
                .HasConstraintName("FKg1ljml13tp150rdjqmgdrfuf0");

            entity.HasOne(d => d.IdEquipoANavigation).WithMany(p => p.PartidoIdEquipoANavigations)
                .HasForeignKey(d => d.IdEquipoA)
                .HasConstraintName("FKjj74vtfepi94boow37l9xe3qk");

            entity.HasOne(d => d.IdEquipoBNavigation).WithMany(p => p.PartidoIdEquipoBNavigations)
                .HasForeignKey(d => d.IdEquipoB)
                .HasConstraintName("FK1r92fwbcnpj98vj9lvn6imonf");
        });

        modelBuilder.Entity<Sancione>(entity =>
        {
            entity.HasKey(e => e.IdSancion).HasName("PRIMARY");

            entity.ToTable("sanciones");

            entity.HasIndex(e => e.IdJugador, "FKpsu5g6ywvj6slnyvkixfwembd");

            entity.Property(e => e.IdSancion)
                .HasColumnType("bigint(20)")
                .HasColumnName("id_sancion");
            entity.Property(e => e.Activo)
                .HasColumnType("bit(1)")
                .HasColumnName("activo");
            entity.Property(e => e.FechaSancion).HasColumnName("fecha_sancion");
            entity.Property(e => e.IdJugador)
                .HasColumnType("bigint(20)")
                .HasColumnName("id_jugador");
            entity.Property(e => e.Observacion)
                .HasMaxLength(255)
                .HasColumnName("observacion");
            entity.Property(e => e.PartidosSuspencion)
                .HasColumnType("int(11)")
                .HasColumnName("partidos_suspencion");
            entity.Property(e => e.Tipo)
                .HasMaxLength(255)
                .HasColumnName("tipo");

            entity.HasOne(d => d.IdJugadorNavigation).WithMany(p => p.Sanciones)
                .HasForeignKey(d => d.IdJugador)
                .HasConstraintName("FKpsu5g6ywvj6slnyvkixfwembd");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PRIMARY");

            entity.ToTable("usuarios");

            entity.Property(e => e.IdUsuario)
                .HasColumnType("bigint(20)")
                .HasColumnName("id_usuario");
            entity.Property(e => e.Activo)
                .HasColumnType("bit(1)")
                .HasColumnName("activo");
            entity.Property(e => e.Apellidos)
                .HasMaxLength(255)
                .HasColumnName("apellidos");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .HasColumnName("email");
            entity.Property(e => e.Nombres)
                .HasMaxLength(255)
                .HasColumnName("nombres");
            entity.Property(e => e.Password)
                .HasMaxLength(255)
                .HasColumnName("password");
            entity.Property(e => e.Rol)
                .HasColumnType("enum('ANFITRION','JUGADOR')")
                .HasColumnName("rol");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
