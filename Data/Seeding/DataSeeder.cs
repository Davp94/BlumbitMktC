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

        _logger.LogInformation(
            "Data seeding completed. Roles: {Roles}, Permisos: {Permisos}, Usuarios: {Usuarios}, Categorias: {Categorias}, Productos: {Productos}",
            await _context.Roles.CountAsync(),
            await _context.Permisos.CountAsync(),
            await _context.Usuarios.CountAsync(),
            await _context.Categorias.CountAsync(),
            await _context.Productos.CountAsync());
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

    private static string PermisoKey(string subject, string action)
        => $"{subject.Trim().ToLowerInvariant()}:{action.Trim().ToLowerInvariant()}";

    private static string Truncate(string value, int maxLength)
        => value.Length <= maxLength ? value : value[..maxLength];
}
