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

    public DbSet<Categorias> Categorias => Set<Categorias>();

    public DbSet<Productos> Productos => Set<Productos>();

    public DbSet<Proveedores> Proveedores => Set<Proveedores>();

    public DbSet<Clientes> Clientes => Set<Clientes>();

    public DbSet<Sucursales> Sucursales => Set<Sucursales>();

    public DbSet<Almacenes> Almacenes => Set<Almacenes>();

    public DbSet<AlmacenProducto> AlmacenProductos => Set<AlmacenProducto>();

    public DbSet<Compras> Compras => Set<Compras>();

    public DbSet<DetalleCompra> DetallesCompra => Set<DetalleCompra>();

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

        modelBuilder.Entity<Productos>(entity =>
        {
            entity.ToTable("productos");

            entity.HasKey(producto => producto.Id);

            entity.Property(producto => producto.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            entity.Property(producto => producto.Nombre)
                .HasColumnName("nombre")
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(producto => producto.Descripcion)
                .HasColumnName("descripcion")
                .HasColumnType("text");

            entity.Property(producto => producto.CodigoBarra)
                .HasColumnName("codigo_barra")
                .HasMaxLength(100);

            entity.Property(producto => producto.UnidadMedida)
                .HasColumnName("unidad_medida")
                .HasMaxLength(50);

            entity.Property(producto => producto.Marca)
                .HasColumnName("marca")
                .HasMaxLength(100);

            entity.Property(producto => producto.CategoriaId)
                .HasColumnName("categoria_id")
                .IsRequired();

            entity.Property(producto => producto.PrecioVentaActual)
                .HasColumnName("precio_venta_actual")
                .HasPrecision(12, 2)
                .IsRequired();

            entity.Property(producto => producto.StockMinimo)
                .HasColumnName("stock_minimo");

            entity.Property(producto => producto.Imagen)
                .HasColumnName("imagen")
                .HasMaxLength(255);

            entity.Property(producto => producto.Estado)
                .HasColumnName("estado")
                .IsRequired();

            entity.Property(producto => producto.FechaRegistro)
                .HasColumnName("fecha_registro")
                .HasColumnType("date")
                .IsRequired();

            entity.HasOne(producto => producto.Categoria)
                .WithMany()
                .HasForeignKey(producto => producto.CategoriaId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<Almacenes>(entity =>
        {
            entity.HasOne(almacen => almacen.Sucursal)
                .WithMany(sucursal => sucursal.Almacenes)
                .HasForeignKey(almacen => almacen.SucursalId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<Roles>()
            .HasMany(r => r.Permisos)
            .WithMany(p=>p.Roles)
            .UsingEntity(j=>j.ToTable("permiso_role"));
    }

}
