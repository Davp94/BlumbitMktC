using System.Diagnostics;
using System.Text;
using Amazon.Runtime;
using Amazon.S3;
using BlumbitMktC.Authorization;
using BlumbitMktC.Common;
using BlumbitMktC.Configs;
using BlumbitMktC.Data;
using BlumbitMktC.Data.Seeding;
using BlumbitMktC.Exceptions;
using BlumbitMktC.Repository;
using BlumbitMktC.Services;
using BlumbitMktC.Validators;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.IdentityModel.Tokens.Experimental;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = ctx =>
    {
        var http = ctx.HttpContext;
        ctx.ProblemDetails.Instance = $"{http.Request.Method} {http.Request.Path}";
        ctx.ProblemDetails.Extensions["traceId"] = Activity.Current.Id;
    };
});
//add config S3
builder.Services.Configure<S3Options>(builder.Configuration.GetSection(S3Options.SectionName));

builder.Services.AddSingleton<IAmazonS3>(sp =>
{
    var awsService = sp.GetRequiredService<IOptions<S3Options>>().Value;
    var config = new AmazonS3Config
    {
        ServiceURL = awsService.ServiceUrl,
        AuthenticationRegion = awsService.Region,
        ForcePathStyle = !string.IsNullOrWhiteSpace(awsService.ServiceUrl)
    };
    return new AmazonS3Client(new BasicAWSCredentials(awsService.AccessKey, awsService.Secretkey), config);
});

//Add config DB
var connectionString =  builder.Configuration.GetConnectionString("DefaultConnection");

//add configs
builder.Services.Configure<JwtSetting>(builder.Configuration.GetSection(JwtSetting.SectionName));
var jwtSettings = builder.Configuration.GetSection(JwtSetting.SectionName).Get<JwtSetting>()
    ??throw new InvalidOperationException("jwtConfiguration no encontrado");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(option =>
    {
        option.MapInboundClaims = false;
        option.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtSettings.Audience,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),
            NameClaimType = AuthClaims.Name,
            RoleClaimType = AuthClaims.Role
        };
    });
builder.Services.AddAuthorization();
builder.Services.AddSingleton<IAuthorizationPolicyProvider, PermisoPolicyProvider>();
builder.Services.AddScoped<IAuthorizationHandler, PermisoAuthorizationHandler>();
//add error handlers
builder.Services.AddExceptionHandler<AppExceptionHandler>();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// Add services to the container.

builder.Services.AddDbContext<AppDbContext>(options => 
    options.UseNpgsql(connectionString));

//repositories
builder.Services.AddScoped<RolesRepository>();
builder.Services.AddScoped<CategoriasRepository>();
builder.Services.AddScoped<ProveedoresRepository>();
builder.Services.AddScoped<ClientesRepository>();
builder.Services.AddScoped<SucursalesRepository>();
builder.Services.AddScoped<AlmacenesRepository>();
builder.Services.AddScoped<ComprasRepository>();
builder.Services.AddScoped<AlmacenProductoRepository>();
builder.Services.AddScoped<IUsuarioRepository, UsuariosRepository>();
builder.Services.AddScoped<IProductoRepository, ProductoRepository>();

//services
builder.Services.AddScoped<IFileStorageService, FileService>();
builder.Services.AddHostedService<BucketInitializer>();
builder.Services.AddScoped<RolesService>();
builder.Services.AddScoped<ICategoriasService, CategoriasService>();
builder.Services.AddScoped<IProveedoresService, ProveedoresService>();
builder.Services.AddScoped<IClientesService, ClientesService>();
builder.Services.AddScoped<ISucursalesService, SucursalesService>();
builder.Services.AddScoped<IAlmacenesService, AlmacenesService>();
builder.Services.AddScoped<IComprasService, ComprasService>();
builder.Services.AddScoped<IUsuariosService, UsuariosService>();
builder.Services.AddScoped<IProductoService, ProductoService>();
builder.Services.AddScoped<IAuthService, AuthService>();

//data seeding
builder.Services.AddScoped<DataSeeder>();

//fluent validators
builder.Services.AddValidatorsFromAssemblyContaining<CreateRolValidator>();


builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

using (var migrationScope = app.Services.CreateScope())
{
    var dbContext = migrationScope.ServiceProvider.GetRequiredService<AppDbContext>();
    await dbContext.Database.MigrateAsync();
}

if (app.Configuration.GetValue<bool>("DataSeeding:Enabled"))
{
    using var scope = app.Services.CreateScope();
    var seeder = scope.ServiceProvider.GetRequiredService<DataSeeder>();
    await seeder.SeedAsync();
}

app.UseExceptionHandler(new ExceptionHandlerOptions
{
    SuppressDiagnosticsCallback = ctx => ctx.HttpContext.Response.StatusCode < 500
});

app.UseStatusCodePages();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "BlumbitMktc API v1");
    });
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
