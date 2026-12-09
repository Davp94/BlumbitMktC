using BlumbitMktC.Data;
using BlumbitMktC.Repository;
using BlumbitMktC.Services;
using BlumbitMktC.Validators;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

//Add config DB
var connectionString =  builder.Configuration.GetConnectionString("DefaultConnection");

// Add services to the container.

builder.Services.AddDbContext<AppDbContext>(options => 
    options.UseNpgsql(connectionString));

//repositories
builder.Services.AddScoped<RolesRepository>();
builder.Services.AddScoped<IUsuarioRepository, UsuariosRepository>();

//services
builder.Services.AddScoped<RolesService>();
builder.Services.AddScoped<IUsuariosService, UsuariosService>();

//fluent validators
builder.Services.AddValidatorsFromAssemblyContaining<CreateRolValidator>();


builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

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

app.UseAuthorization();

app.MapControllers();

app.Run();
