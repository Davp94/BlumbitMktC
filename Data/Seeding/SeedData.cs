namespace BlumbitMktC.Data.Seeding;

public static class SeedData
{
    public const int UserCount = 10;
    public const int CategoryCount = 20;
    public const int ProductCount = 10_000;
    public const string DefaultUserPassword = "Password123!";

    public static readonly string[] Actions = ["create", "update", "delete", "read"];

    public static readonly string[] Subjects =
    [
        "usuarios",
        "ventas",
        "clientes",
        "almacenes",
        "sucursales",
        "inventario",
        "compras",
        "proveedores"
    ];

    public static readonly IReadOnlyDictionary<string, string[]> RoleSubjects =
        new Dictionary<string, string[]>
        {
            ["ADMIN"] = Subjects,
            ["RRHH"] = ["usuarios"],
            ["VENTAS"] = ["ventas", "clientes", "almacenes", "sucursales", "inventario"],
            ["COMPRAS"] = ["compras", "proveedores", "almacenes", "sucursales", "inventario"]
        };

    public static readonly IReadOnlyDictionary<string, string> RoleDescriptions =
        new Dictionary<string, string>
        {
            ["ADMIN"] = "Acceso total a todos los modulos y acciones del sistema",
            ["RRHH"] = "Gestion de usuarios",
            ["VENTAS"] = "Gestion de ventas, clientes, almacenes, sucursales e inventario",
            ["COMPRAS"] = "Gestion de compras, proveedores, almacenes, sucursales e inventario"
        };

    // 10 users distributed across the 4 roles (at least one per role)
    public static readonly string[] UserRoleAssignment =
    [
        "ADMIN",
        "ADMIN",
        "RRHH",
        "RRHH",
        "VENTAS",
        "VENTAS",
        "VENTAS",
        "COMPRAS",
        "COMPRAS",
        "COMPRAS"
    ];

    public static readonly string[] CategoryNames =
    [
        "Alimentos",
        "Bebidas",
        "Lacteos",
        "Panaderia",
        "Carnes",
        "Frutas y Verduras",
        "Limpieza",
        "Higiene Personal",
        "Ferreteria",
        "Electronica",
        "Hogar",
        "Ropa",
        "Calzado",
        "Papeleria",
        "Jugueteria",
        "Deportes",
        "Farmacia",
        "Mascotas",
        "Automotriz",
        "Herramientas"
    ];

    public static readonly string[] UnitsOfMeasure =
    [
        "Unidad",
        "Caja",
        "Paquete",
        "Kilogramo",
        "Litro",
        "Metro",
        "Docena",
        "Botella"
    ];
}
