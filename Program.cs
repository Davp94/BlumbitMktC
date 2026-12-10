using System.Diagnostics;
using BlumbitMktC.Data;
using BlumbitMktC.Exceptions;
using BlumbitMktC.Repository;
using BlumbitMktC.Services;
using BlumbitMktC.Validators;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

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

//Add config DB
var connectionString =  builder.Configuration.GetConnectionString("DefaultConnection");

//add error handlers
builder.Services.AddExceptionHandler<AppExceptionHandler>();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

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

app.UseAuthorization();

app.MapControllers();

app.Run();
