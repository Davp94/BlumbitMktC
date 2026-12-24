using BlumbitMktC.Entities;
using Bogus;
using Microsoft.EntityFrameworkCore;

namespace BlumbitMktC.Data.Seeding;

public class DataSeeder(
    AppDbContext context,
    ILogger<DataSeeder> logger)
{
    private const int BogusSeed = 20261217;
    private const int ProductBatchSize = 1000;

    private readonly AppDbContext _context = context;
    private readonly ILogger<DataSeeder> _logger = logger;

    public async Task SeedAsync()
    {
        Randomizer.Seed = new Random(BogusSeed);

        await SeedRolesAndPermisosAsync();
        await SeedUsersAsync();
        await SeedCategoriasAsync();
        await SeedProductosAsync();
        await SeedProveedoresAsync();
        await SeedClientesAsync();
        await SeedSucursalesAsync();
        await SeedAlmacenesAsync();
        await SeedComprasAsync();
        await SeedAlmacenProductoAsync();

        _logger.LogInformation(
            "Data seeding completed. Roles: {Roles}, Permisos: {Permisos}, Usuarios: {Usuarios}, Categorias: {Categorias}, Productos: {Productos}, Proveedores: {Proveedores}, Clientes: {Clientes}, Sucursales: {Sucursales}, Almacenes: {Almacenes}, Compras: {Compras}, DetalleCompras: {DetalleCompras}, AlmacenProductos: {AlmacenProductos}",
            await _context.Roles.CountAsync(),
            await _context.Permisos.CountAsync(),
            await _context.Usuarios.CountAsync(),
            await _context.Categorias.CountAsync(),
            await _context.Productos.CountAsync(),
            await _context.Proveedores.CountAsync(),
            await _context.Clientes.CountAsync(),
            await _context.Sucursales.CountAsync(),
            await _context.Almacenes.CountAsync(),
            await _context.Compras.CountAsync(),
            await _context.DetallesCompra.CountAsync(),
            await _context.AlmacenProductos.CountAsync());
    }

    private async Task SeedRolesAndPermisosAsync()
    {
        var existingPermisos = await _context.Permisos.ToListAsync();
        var permisosByKey = existingPermisos.ToDictionary(
            p => PermisoKey(p.Subject, p.Action),
            StringComparer.OrdinalIgnoreCase);

        foreach (var subject in SeedData.Subjects)
        {
            foreach (var action in SeedData.Actions)
            {
                var key = PermisoKey(subject, action);
                if (permisosByKey.ContainsKey(key))
                {
                    continue;
                }

                var permiso = new Permisos
                {
                    Nombre = $"{action} {subject}",
                    Descripcion = $"Permite {action} en {subject}",
                    Subject = subject,
                    Action = action
                };

                _context.Permisos.Add(permiso);
                permisosByKey[key] = permiso;
            }
        }

        // Persist new permissions first so they get ids before being linked to roles.
        await _context.SaveChangesAsync();

        var existingRoles = await _context.Roles
            .Include(r => r.Permisos)
            .ToListAsync();

        foreach (var (roleName, subjects) in SeedData.RoleSubjects)
        {
            var rol = existingRoles.FirstOrDefault(r =>
                string.Equals(r.Nombre, roleName, StringComparison.OrdinalIgnoreCase));

            if (rol is null)
            {
                rol = new Roles
                {
                    Nombre = roleName,
                    Descripcion = SeedData.RoleDescriptions[roleName]
                };
                _context.Roles.Add(rol);
            }

            foreach (var subject in subjects)
            {
                foreach (var action in SeedData.Actions)
                {
                    var permiso = permisosByKey[PermisoKey(subject, action)];
                    if (rol.Permisos.All(p => p.Id != permiso.Id))
                    {
                        rol.Permisos.Add(permiso);
                    }
                }
            }
        }

        await _context.SaveChangesAsync();
    }

    private async Task SeedUsersAsync()
    {
        Randomizer.Seed = new Random(BogusSeed);

        var roles = await _context.Roles.ToListAsync();
        var rolesByName = roles.ToDictionary(
            r => r.Nombre,
            StringComparer.OrdinalIgnoreCase);

        var existingEmails = (await _context.Usuarios
            .AsNoTracking()
            .Select(u => u.Email)
            .ToListAsync())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var usedNames = (await _context.Usuarios
            .AsNoTracking()
            .Select(u => u.Name)
            .ToListAsync())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var faker = new Faker("es");
        var roleAssignmentIndex = 0;
        var newUsers = new List<Usuarios>();
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(SeedData.DefaultUserPassword);

        // Generate the same deterministic list every run and insert only missing users.
        for (var i = 0; i < SeedData.UserCount; i++)
        {
            var roleName = SeedData.UserRoleAssignment[roleAssignmentIndex++ % SeedData.UserRoleAssignment.Length];
            var rawName = Truncate(faker.Name.FullName(), 50);
            var firstName = rawName.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? $"user{i + 1}";
            var email = faker.Internet.Email(firstName, $"{i + 1}").ToLowerInvariant();

            if (existingEmails.Contains(email))
            {
                continue;
            }

            var name = rawName;
            var suffix = 1;
            while (!usedNames.Add(name))
            {
                var suffixText = $" {++suffix}";
                name = Truncate(rawName, 50 - suffixText.Length) + suffixText;
            }

            existingEmails.Add(email);

            if (!rolesByName.TryGetValue(roleName, out var rol))
            {
                throw new InvalidOperationException($"Seeded role '{roleName}' was not found.");
            }

            newUsers.Add(new Usuarios
            {
                Name = name,
                Email = email,
                Password = passwordHash,
                UsuarioRoles =
                [
                    new UsuarioRoles
                    {
                        Rol = rol,
                        RolId = rol.Id,
                        IsActive = true,
                        CreateAt = DateTime.UtcNow
                    }
                ]
            });
        }

        if (newUsers.Count == 0)
        {
            return;
        }

        _context.Usuarios.AddRange(newUsers);
        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Seeded {Count} users with default password '{Password}'.",
            newUsers.Count,
            SeedData.DefaultUserPassword);
    }

    private async Task SeedCategoriasAsync()
    {
        Randomizer.Seed = new Random(BogusSeed);

        var existingNames = (await _context.Categorias
            .AsNoTracking()
            .Select(c => c.Nombre)
            .ToListAsync())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var faker = new Faker("es");
        var categories = SeedData.CategoryNames
            .Take(SeedData.CategoryCount)
            .Where(nombre => !existingNames.Contains(nombre))
            .Select(nombre => new Categorias
            {
                Nombre = nombre,
                Descripcion = Truncate(faker.Lorem.Sentence(10), 255)
            })
            .ToList();

        if (categories.Count == 0)
        {
            return;
        }

        _context.Categorias.AddRange(categories);
        await _context.SaveChangesAsync();
    }

    private async Task SeedProductosAsync()
    {
        if (await _context.Productos.AnyAsync())
        {
            return;
        }

        Randomizer.Seed = new Random(BogusSeed);

        var categoryIds = await _context.Categorias
            .AsNoTracking()
            .Select(c => c.Id)
            .ToListAsync();

        if (categoryIds.Count == 0)
        {
            throw new InvalidOperationException("No categories available to seed products.");
        }

        var faker = new Faker<Productos>("es")
            .RuleFor(p => p.Nombre, f => Truncate(
                $"{f.Commerce.ProductName()} {f.Commerce.ProductMaterial()}", 200))
            .RuleFor(p => p.Descripcion, f => f.Lorem.Paragraph(2))
            .RuleFor(p => p.CodigoBarra, f => f.Commerce.Ean13())
            .RuleFor(p => p.UnidadMedida, f => f.PickRandom(SeedData.UnitsOfMeasure))
            .RuleFor(p => p.Marca, f => Truncate(f.Company.CompanyName(), 100))
            .RuleFor(p => p.CategoriaId, f => f.PickRandom(categoryIds))
            .RuleFor(p => p.PrecioVentaActual, f => Math.Round(f.Random.Decimal(1m, 5000m), 2))
            .RuleFor(p => p.StockMinimo, f => f.Random.Int(0, 100))
            .RuleFor(p => p.Imagen, f => Truncate(f.Image.PicsumUrl(), 255))
            .RuleFor(p => p.Estado, f => f.Random.Bool(0.9f))
            .RuleFor(p => p.FechaRegistro, f => DateOnly.FromDateTime(f.Date.Past(2)));

        var previousAutoDetect = _context.ChangeTracker.AutoDetectChangesEnabled;
        _context.ChangeTracker.AutoDetectChangesEnabled = false;

        try
        {
            var remaining = SeedData.ProductCount;
            while (remaining > 0)
            {
                var batchSize = Math.Min(ProductBatchSize, remaining);
                var batch = faker.Generate(batchSize);

                _context.Productos.AddRange(batch);
                await _context.SaveChangesAsync();
                _context.ChangeTracker.Clear();

                remaining -= batchSize;
            }
        }
        finally
        {
            _context.ChangeTracker.AutoDetectChangesEnabled = previousAutoDetect;
        }
    }

    private async Task SeedProveedoresAsync()
    {
        if (await _context.Proveedores.AnyAsync())
        {
            return;
        }

        Randomizer.Seed = new Random(BogusSeed);

        var faker = new Faker("es");
        var proveedores = Enumerable.Range(0, SeedData.ProveedorCount)
            .Select(_ =>
            {
                var razonSocial = Truncate(faker.Company.CompanyName(), 255);
                return new Proveedores
                {
                    RazonSocial = razonSocial,
                    NroIdentificacion = faker.Random.Int(10_000_000, 99_999_999).ToString(),
                    Contacto = Truncate(faker.Name.FullName(), 100),
                    Telefono = Truncate(faker.Phone.PhoneNumber(), 20),
                    Correo = Truncate(faker.Internet.Email(), 150),
                    Observaciones = faker.Random.Bool(0.3f) ? faker.Lorem.Sentence(8) : null,
                    Estado = faker.Random.Bool(0.9f)
                };
            })
            .ToList();

        _context.Proveedores.AddRange(proveedores);
        await _context.SaveChangesAsync();
    }

    private async Task SeedClientesAsync()
    {
        if (await _context.Clientes.AnyAsync())
        {
            return;
        }

        Randomizer.Seed = new Random(BogusSeed);

        var faker = new Faker("es");
        var clientes = Enumerable.Range(0, SeedData.ClienteCount)
            .Select(_ => new Clientes
            {
                NombreCompleto = Truncate(faker.Name.FullName(), 200),
                NroIdentificacion = faker.Random.Int(10_000_000, 99_999_999).ToString(),
                FechaNacimiento = faker.Random.Bool(0.7f)
                    ? DateOnly.FromDateTime(faker.Date.Past(60, DateTime.Today.AddYears(-18)))
                    : null,
                Telefono = Truncate(faker.Phone.PhoneNumber(), 20),
                Correo = faker.Random.Bool(0.8f) ? Truncate(faker.Internet.Email(), 150) : null,
                Estado = faker.Random.Bool(0.9f)
            })
            .ToList();

        _context.Clientes.AddRange(clientes);
        await _context.SaveChangesAsync();
    }

    private async Task SeedSucursalesAsync()
    {
        if (await _context.Sucursales.AnyAsync())
        {
            return;
        }

        Randomizer.Seed = new Random(BogusSeed);

        var faker = new Faker("es");
        var sucursales = Enumerable.Range(0, SeedData.SucursalCount)
            .Select(i => new Sucursales
            {
                Nombre = Truncate(SeedData.SucursalNombres[i], 100),
                Direccion = Truncate(faker.Address.FullAddress(), 255),
                Telefono = Truncate(faker.Phone.PhoneNumber(), 20),
                Ciudad = Truncate(SeedData.Ciudades[i], 100)
            })
            .ToList();

        _context.Sucursales.AddRange(sucursales);
        await _context.SaveChangesAsync();
    }

    private async Task SeedAlmacenesAsync()
    {
        if (await _context.Almacenes.AnyAsync())
        {
            return;
        }

        Randomizer.Seed = new Random(BogusSeed);

        var faker = new Faker("es");
        var sucursales = await _context.Sucursales
            .AsNoTracking()
            .OrderBy(s => s.Id)
            .ToListAsync();

        if (sucursales.Count == 0)
        {
            throw new InvalidOperationException("No branches available to seed warehouses.");
        }

        var almacenes = new List<Almacenes>();
        foreach (var sucursal in sucursales)
        {
            for (var i = 0; i < SeedData.AlmacenesPorSucursal; i++)
            {
                var nombre = SeedData.AlmacenNombres[i % SeedData.AlmacenNombres.Length];
                almacenes.Add(new Almacenes
                {
                    Nombre = Truncate($"{nombre} {sucursal.Nombre}", 100),
                    Codigo = Truncate($"ALM-{sucursal.Id:D3}-{i + 1:D2}", 100),
                    Descripcion = faker.Random.Bool(0.7f) ? faker.Lorem.Sentence(8) : null,
                    SucursalId = sucursal.Id
                });
            }
        }

        _context.Almacenes.AddRange(almacenes);
        await _context.SaveChangesAsync();
    }

    private async Task SeedComprasAsync()
    {
        if (await _context.Compras.AnyAsync())
        {
            return;
        }

        Randomizer.Seed = new Random(BogusSeed);

        var faker = new Faker("es");
        var proveedorIds = await _context.Proveedores
            .AsNoTracking()
            .Select(p => p.Id)
            .ToListAsync();
        var userIds = await _context.Usuarios
            .AsNoTracking()
            .Select(u => u.Id)
            .ToListAsync();
        var productoIds = await _context.Productos
            .AsNoTracking()
            .Select(p => p.Id)
            .ToListAsync();
        var almacenIds = await _context.Almacenes
            .AsNoTracking()
            .Select(a => a.Id)
            .ToListAsync();

        if (proveedorIds.Count == 0 || userIds.Count == 0 || productoIds.Count == 0 || almacenIds.Count == 0)
        {
            throw new InvalidOperationException(
                "Providers, users, products and warehouses are required to seed purchases.");
        }

        for (var i = 0; i < SeedData.CompraCount; i++)
        {
            var detallesCount = faker.Random.Int(1, 5);
            var detalles = new List<DetalleCompra>();

            for (var j = 0; j < detallesCount; j++)
            {
                detalles.Add(new DetalleCompra
                {
                    ProductoId = faker.PickRandom(productoIds),
                    AlmacenId = faker.PickRandom(almacenIds),
                    Cantidad = faker.Random.Int(1, 50),
                    PrecioUnitarioCompra = Math.Round(faker.Random.Decimal(5m, 500m), 2),
                    Observaciones = faker.Random.Bool(0.2f) ? faker.Lorem.Sentence(6) : null
                });
            }

            var subtotal = detalles.Sum(d => (decimal)d.Cantidad * d.PrecioUnitarioCompra);
            var isAnulada = faker.Random.Bool(0.15f);

            var compra = new Compras
            {
                Codigo = $"TMP-{BogusSeed}-{i:D6}",
                Fecha = DateTime.SpecifyKind(faker.Date.Past(1), DateTimeKind.Unspecified),
                ProveedorId = faker.PickRandom(proveedorIds),
                UserId = faker.PickRandom(userIds),
                DescuentoTotal = faker.Random.Bool(0.4f)
                    ? Math.Round(subtotal * (decimal)faker.Random.Double(0, 0.15), 2)
                    : null,
                Estado = isAnulada ? SeedData.CompraEstadoAnulada : SeedData.CompraEstadoRegistrada,
                Detalle = faker.Lorem.Sentence(8),
                Observaciones = faker.Random.Bool(0.3f) ? faker.Lorem.Sentence(10) : null
            };

            _context.Compras.Add(compra);
            await _context.SaveChangesAsync();

            compra.Codigo = $"COMP-{compra.Id:D6}";

            foreach (var detalle in detalles)
            {
                detalle.CompraId = compra.Id;
            }

            _context.DetallesCompra.AddRange(detalles);
            await _context.SaveChangesAsync();
        }
    }

    private async Task SeedAlmacenProductoAsync()
    {
        if (await _context.AlmacenProductos.AnyAsync())
        {
            return;
        }

        Randomizer.Seed = new Random(BogusSeed);

        var faker = new Faker("es");
        var today = DateOnly.FromDateTime(DateTime.Today);

        var stock = new Dictionary<(int AlmacenId, int ProductoId), int>();

        // Reflect stock added by registered purchases.
        var purchased = await _context.DetallesCompra
            .AsNoTracking()
            .Where(d => d.Compra.Estado == SeedData.CompraEstadoRegistrada)
            .GroupBy(d => new { d.AlmacenId, d.ProductoId })
            .Select(g => new
            {
                g.Key.AlmacenId,
                g.Key.ProductoId,
                Cantidad = g.Sum(d => d.Cantidad)
            })
            .ToListAsync();

        foreach (var item in purchased)
        {
            stock[(item.AlmacenId, item.ProductoId)] = item.Cantidad;
        }

        var almacenIds = await _context.Almacenes
            .AsNoTracking()
            .Select(a => a.Id)
            .ToListAsync();
        var productoIds = await _context.Productos
            .AsNoTracking()
            .Select(p => p.Id)
            .ToListAsync();

        if (almacenIds.Count == 0 || productoIds.Count == 0)
        {
            return;
        }

        var random = new Random(BogusSeed + 1);
        foreach (var almacenId in almacenIds)
        {
            var baseProductIds = productoIds
                .OrderBy(_ => random.Next())
                .Take(SeedData.ProductosPorAlmacen)
                .ToList();

            foreach (var productoId in baseProductIds)
            {
                var key = (almacenId, productoId);
                stock[key] = stock.GetValueOrDefault(key) + faker.Random.Int(0, 500);
            }
        }

        var registros = stock
            .Where(entry => entry.Value > 0)
            .Select(entry => new AlmacenProducto
            {
                AlmacenId = entry.Key.AlmacenId,
                ProductoId = entry.Key.ProductoId,
                CantidadActual = entry.Value,
                FechaActualizacion = today
            })
            .ToList();

        _context.AlmacenProductos.AddRange(registros);
        await _context.SaveChangesAsync();
    }

    private static string PermisoKey(string subject, string action)
        => $"{subject.Trim().ToLowerInvariant()}:{action.Trim().ToLowerInvariant()}";

    private static string Truncate(string value, int maxLength)
        => value.Length <= maxLength ? value : value[..maxLength];
}
