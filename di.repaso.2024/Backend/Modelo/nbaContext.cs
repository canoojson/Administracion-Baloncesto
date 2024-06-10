using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace di.repaso._2024.Backend.Modelo;

public partial class nbaContext : DbContext
{
    public nbaContext()
    {
    }

    public nbaContext(DbContextOptions<nbaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<equipo> equipos { get; set; }

    public virtual DbSet<estadistica> estadisticas { get; set; }

    public virtual DbSet<jugadore> jugadores { get; set; }

    public virtual DbSet<partido> partidos { get; set; }

    // La clave no se guarda en el código: la conexión se lee de la variable de entorno NBA_CONEXION.
    // Ejemplo: server=localhost;port=3306;user=USUARIO;password=CLAVE;database=nba
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (optionsBuilder.IsConfigured) return;

        string conexion = Environment.GetEnvironmentVariable("NBA_CONEXION")
            ?? throw new InvalidOperationException("Falta la variable de entorno NBA_CONEXION con la conexión a MySQL.");

        optionsBuilder.UseLazyLoadingProxies().UseMySQL(conexion);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<equipo>(entity =>
        {
            entity.HasKey(e => e.Nombre).HasName("PRIMARY");
        });

        modelBuilder.Entity<estadistica>(entity =>
        {
            entity.HasKey(e => new { e.temporada, e.jugador }).HasName("PRIMARY");

            entity.HasOne(d => d.jugadorNavigation).WithMany(p => p.estadisticas)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("estadisticas_ibfk_1");
        });

        modelBuilder.Entity<jugadore>(entity =>
        {
            entity.HasKey(e => e.codigo).HasName("PRIMARY");

            entity.HasOne(d => d.Nombre_equipoNavigation).WithMany(p => p.jugadores).HasConstraintName("jugadores_ibfk_1");
        });

        modelBuilder.Entity<partido>(entity =>
        {
            entity.HasKey(e => e.codigo).HasName("PRIMARY");

            entity.HasOne(d => d.equipo_localNavigation).WithMany(p => p.partidoequipo_localNavigations).HasConstraintName("partidos_ibfk_1");

            entity.HasOne(d => d.equipo_visitanteNavigation).WithMany(p => p.partidoequipo_visitanteNavigations).HasConstraintName("partidos_ibfk_2");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
