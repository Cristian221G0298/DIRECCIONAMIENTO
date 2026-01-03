using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace DIRECCIONAMIENTO.Models.Entities;

public partial class DireccionamientoContext : DbContext
{
    public DireccionamientoContext()
    {
    }

    public DireccionamientoContext(DbContextOptions<DireccionamientoContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Ejercicios> Ejercicios { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) => optionsBuilder.UseMySql("server=localhost;user=root;database=Direccionamiento;password=root", Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.0.36-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Ejercicios>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("ejercicios");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Cidr).HasColumnName("cidr");
            entity.Property(e => e.Ip)
                .HasMaxLength(15)
                .HasColumnName("ip");
            entity.Property(e => e.Resultado)
                .HasColumnType("json")
                .HasColumnName("resultado");
            entity.Property(e => e.Subredes).HasColumnName("subredes");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
