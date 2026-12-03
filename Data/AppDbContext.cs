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
    }

}
