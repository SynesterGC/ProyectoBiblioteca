using System;
using System.Collections.Generic;
using Biblioteca.Domain.Entities;
using Microsoft.EntityFrameworkCore;


namespace Biblioteca.Infrastructure.Data;

public partial class DbBibliotecaContext : DbContext
{
    public DbBibliotecaContext()
    {
    }

    public DbBibliotecaContext(DbContextOptions<DbBibliotecaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Autor> Autors { get; set; }

    public virtual DbSet<Categoria> Categorias { get; set; }

    public virtual DbSet<Ejemplar> Ejemplares { get; set; }

    public virtual DbSet<Libro> Libros { get; set; }

    public virtual DbSet<Prestamo> Prestamos { get; set; }

    public virtual DbSet<Reserva> Reservas { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresEnum("rol_usuario", new[] { "Lector", "Admin" });

        modelBuilder.Entity<Autor>(entity =>
        {
            entity.HasKey(e => e.AutorId).HasName("autor_pkey");

            entity.ToTable("autor");

            entity.Property(e => e.AutorId).HasColumnName("autor_id");
            entity.Property(e => e.Nombre)
                .HasMaxLength(200)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.HasKey(e => e.CategoriaId).HasName("categoria_pkey");

            entity.ToTable("categoria");

            entity.Property(e => e.CategoriaId).HasColumnName("categoria_id");
            entity.Property(e => e.ClasificacionEdad)
                .HasMaxLength(200)
                .HasColumnName("clasificacion_edad");
            entity.Property(e => e.Formato)
                .HasMaxLength(200)
                .HasColumnName("formato");
            entity.Property(e => e.Tematica)
                .HasMaxLength(200)
                .HasColumnName("tematica");
        });

        modelBuilder.Entity<Ejemplar>(entity =>
        {
            entity.HasKey(e => e.EjemplarId).HasName("ejemplar_pkey");

            entity.ToTable("ejemplar");

            entity.Property(e => e.EjemplarId).HasColumnName("ejemplar_id");
            entity.Property(e => e.Cantidad).HasColumnName("cantidad");
            entity.Property(e => e.LibroId).HasColumnName("libro_id");

            entity.HasOne(d => d.Libro).WithMany(p => p.Ejemplars)
                .HasForeignKey(d => d.LibroId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ejemplar_libro_id_fkey");
        });

        modelBuilder.Entity<Libro>(entity =>
        {
            entity.HasKey(e => e.LibroId).HasName("libro_pkey");

            entity.ToTable("libro");

            entity.HasIndex(e => e.Isbn, "libro_isbn_key").IsUnique();

            entity.Property(e => e.LibroId).HasColumnName("libro_id");
            entity.Property(e => e.FechaPublicacion).HasColumnName("fecha_publicacion");
            entity.Property(e => e.Isbn).HasColumnName("isbn");
            entity.Property(e => e.Titulo)
                .HasMaxLength(200)
                .HasColumnName("titulo");

            entity.HasMany(d => d.Autors).WithMany(p => p.Libros)
                .UsingEntity<Dictionary<string, object>>(
                    "LibroAutor",
                    r => r.HasOne<Autor>().WithMany()
                        .HasForeignKey("AutorId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("libro_autor_autor_id_fkey"),
                    l => l.HasOne<Libro>().WithMany()
                        .HasForeignKey("LibroId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("libro_autor_libro_id_fkey"),
                    j =>
                    {
                        j.HasKey("LibroId", "AutorId").HasName("libro_autor_pkey");
                        j.ToTable("libro_autor");
                        j.IndexerProperty<int>("LibroId").HasColumnName("libro_id");
                        j.IndexerProperty<int>("AutorId").HasColumnName("autor_id");
                    });

            entity.HasMany(d => d.Categoria).WithMany(p => p.Libros)
                .UsingEntity<Dictionary<string, object>>(
                    "LibroCategorium",
                    r => r.HasOne<Categoria>().WithMany()
                        .HasForeignKey("CategoriaId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("libro_categoria_categoria_id_fkey"),
                    l => l.HasOne<Libro>().WithMany()
                        .HasForeignKey("LibroId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("libro_categoria_libro_id_fkey"),
                    j =>
                    {
                        j.HasKey("LibroId", "CategoriaId").HasName("libro_categoria_pkey");
                        j.ToTable("libro_categoria");
                        j.IndexerProperty<int>("LibroId").HasColumnName("libro_id");
                        j.IndexerProperty<int>("CategoriaId").HasColumnName("categoria_id");
                    });

            entity.HasMany(d => d.Reservas).WithMany(p => p.Libros)
                .UsingEntity<Dictionary<string, object>>(
                    "LibroReserva",
                    r => r.HasOne<Reserva>().WithMany()
                        .HasForeignKey("ReservaId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("libro_reserva_reserva_id_fkey"),
                    l => l.HasOne<Libro>().WithMany()
                        .HasForeignKey("LibroId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("libro_reserva_libro_id_fkey"),
                    j =>
                    {
                        j.HasKey("LibroId", "ReservaId").HasName("libro_reserva_pkey");
                        j.ToTable("libro_reserva");
                        j.IndexerProperty<int>("LibroId").HasColumnName("libro_id");
                        j.IndexerProperty<int>("ReservaId").HasColumnName("reserva_id");
                    });
        });

        modelBuilder.Entity<Prestamo>(entity =>
        {
            entity.HasKey(e => e.PrestamoId).HasName("prestamo_pkey");

            entity.ToTable("prestamo");

            entity.Property(e => e.PrestamoId).HasColumnName("prestamo_id");
            entity.Property(e => e.EjemplarId).HasColumnName("ejemplar_id");
            entity.Property(e => e.FechaDevolver).HasColumnName("fecha_devolver");
            entity.Property(e => e.FechaPrestamo).HasColumnName("fecha_prestamo");
            entity.Property(e => e.Renovaciones).HasColumnName("renovaciones");
            entity.Property(e => e.TipoPrestamo)
                .HasMaxLength(200)
                .HasColumnName("tipo_prestamo");
            entity.Property(e => e.UsuarioId).HasColumnName("usuario_id");

            entity.HasOne(d => d.Ejemplar).WithMany(p => p.Prestamos)
                .HasForeignKey(d => d.EjemplarId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("prestamo_ejemplar_id_fkey");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Prestamos)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("prestamo_usuario_id_fkey");
        });

        modelBuilder.Entity<Reserva>(entity =>
        {
            entity.HasKey(e => e.ReservaId).HasName("reserva_pkey");

            entity.ToTable("reserva");

            entity.Property(e => e.ReservaId).HasColumnName("reserva_id");
            entity.Property(e => e.EstadoReserva)
                .HasMaxLength(200)
                .HasColumnName("estado_reserva");
            entity.Property(e => e.FechaDisponibilidad)
                .HasMaxLength(200)
                .HasColumnName("fecha_disponibilidad");
            entity.Property(e => e.FechaReserva).HasColumnName("fecha_reserva");
            entity.Property(e => e.LimiteReserva).HasColumnName("limite_reserva");
            entity.Property(e => e.UsuarioId).HasColumnName("usuario_id");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Reservas)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("reserva_usuario_id_fkey");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.UsuarioId).HasName("usuario_pkey");

            entity.ToTable("usuario");

            entity.Property(e => e.UsuarioId).HasColumnName("usuario_id");
            entity.Property(e => e.DatosContacto)
                .HasMaxLength(700)
                .HasColumnName("datos_contacto");
            entity.Property(e => e.Nombre)
                .HasMaxLength(200)
                .HasColumnName("nombre");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
