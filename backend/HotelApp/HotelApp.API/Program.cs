using HotelApp.API.Middlewares;
using HotelApp.Aplicacion.Interfaces;
using HotelApp.Aplicacion.Servicios;
using HotelApp.Dominio.Interfaces.Repositorios;
using HotelApp.Infraestructura.Persistencia.Contexto;
using HotelApp.Infraestructura.Persistencia.Seed;
using HotelApp.Infraestructura.Repositorios;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();


if (builder.Environment.IsDevelopment())
{
    builder.Services.AddDbContext<HotelDbContext>(opt => opt.UseInMemoryDatabase("HotelAppDb"));
}

builder.Services.AddScoped<IHotelRepositorio, HotelRepositorio>();
builder.Services.AddScoped<ICRUDHotelServicio, CRUDHotelServicio>();
builder.Services.AddScoped<IQueryHotelServicio, QueryHotelServicio>();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "API HotelApp", Version = "v1" });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    c.IncludeXmlComments(xmlPath);
});
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    });
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<HotelDbContext>();
    await hoteleseed.SeedAsync(context);
}

app.UseCors("AllowAll");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
