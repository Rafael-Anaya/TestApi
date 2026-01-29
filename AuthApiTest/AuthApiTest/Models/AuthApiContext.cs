using AuthApiTest.Models.AuthApiTest.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace AuthApiTest.Models;

public partial class AuthApiContext : DbContext
{
    public AuthApiContext()
    {
    }

    public AuthApiContext(DbContextOptions<AuthApiContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    public virtual DbSet<Incidencia> Incidencias { get; set; }
    public virtual DbSet<CatCategoria> CatCategorias { get; set; }
    public virtual DbSet<CatSeveridad> CatSeveridad { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Usuarios__3214EC072CB6AC65");

            entity.ToTable(tb => tb.HasTrigger("trg_set_fechas_usuarios"));

            entity.HasIndex(e => e.Email, "UQ__Usuarios__A9D10534DE55465E").IsUnique();

            entity.Property(e => e.Apellidos)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Direccion)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Estado)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.Nombres)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Password)
                .HasMaxLength(120)
                .IsUnicode(false);
            entity.Property(e => e.Telefono)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Incidencia>(entity =>
        {
            entity.ToTable(tb => tb.UseSqlOutputClause(false));

            entity.Property(e => e.CodigoInterno).HasMaxLength(20);
            entity.Property(e => e.Titulo).HasMaxLength(150);
            entity.Property(e => e.Descripcion).HasMaxLength(500);
            entity.Property(e => e.Estado).HasMaxLength(20);

            entity.HasOne(d => d.Usuario)
                .WithMany()
                .HasForeignKey(d => d.UsuarioCreacion);

            entity.HasOne(d => d.Categoria)
                .WithMany()
                .HasForeignKey(d => d.CategoriaId);

            entity.HasOne(d => d.Severidad)
                .WithMany()
                .HasForeignKey(d => d.SeveridadId);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
