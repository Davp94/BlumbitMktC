using System;
using BlumbitMktC.Entities;
using Microsoft.EntityFrameworkCore;

namespace BlumbitMktC.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Roles> Roles => Set<Roles>();

    public DbSet<Usuarios> Usuarios => Set<Usuarios>();

    public DbSet<Permisos> Permisos => Set<Permisos>();

    public DbSet<UsuarioRoles> UsuarioRoles => Set<UsuarioRoles>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        //Fluent API
        modelBuilder.Entity<Usuarios>(entity =>
        {
            entity.ToTable("users");

            entity.HasKey(usuario=>usuario.Id);
            entity.Property(u=>u.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();
            
            entity.Property(u=>u.Name)
                .HasColumnName("name")
                .HasMaxLength(50)
                .IsRequired();
            
            entity.HasIndex(u=>u.Name)
                .IsUnique();

            entity.Property(u=>u.Email)
                .HasColumnName("email")
                .HasMaxLength(200)
                .IsRequired();
            
            entity.HasIndex(u=>u.Email)
                .IsUnique();
            
            entity.Property(u=>u.Password)
                .HasColumnName("password")
                .HasMaxLength(250)
                .IsRequired();  
        });

        //UsuarioROles
        modelBuilder.Entity<UsuarioRoles>(entity =>
        {
            entity.ToTable("role_user");
            entity.HasKey(ur=> ur.Id);
            entity.Property(u=>u.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();
            
            entity.Property(ur => ur.UsuarioId)
                .HasColumnName("usuario_id");
            
            entity.Property(ur=> ur.RolId)
                .HasColumnName("rol_id");
            
            entity.Property(ur=>ur.CreateAt)
                .HasColumnName("created_at")
                .IsRequired();
            
            entity.Property(ur=>ur.IsActive)
                .HasColumnName("is_active")
                .HasDefaultValue(true)
                .IsRequired();
            
            entity.HasOne(ur=>ur.Usuario)
                .WithMany(u=>u.UsuarioRoles)
                .HasForeignKey(ur=>ur.UsuarioId);

            entity.HasOne(ur=>ur.Rol)
                .WithMany(u=>u.UsuarioRoles)
                .HasForeignKey(ur=>ur.RolId);
        });

        modelBuilder.Entity<Permisos>(entity =>
        {
           entity.ToTable("permisos");

           entity.HasKey(p=>p.Id);

           entity.Property(p=>p.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

           entity.Property(p=>p.Nombre)
           .HasColumnName("nombre")
           .HasMaxLength(100)
           .IsRequired();

           entity.Property(p=>p.Descripcion)
           .HasColumnName("descripcion")
           .HasMaxLength(100);

           entity.Property(p=>p.Subject)
           .HasColumnName("subject")
           .HasMaxLength(100)
           .IsRequired();

           entity.Property(p=>p.Action)
           .HasColumnName("action")
           .HasMaxLength(100)
           .IsRequired();
        });

        modelBuilder.Entity<Roles>()
            .HasMany(r => r.Permisos)
            .WithMany(p=>p.Roles)
            .UsingEntity(j=>j.ToTable("permiso_role"));
    }

}
