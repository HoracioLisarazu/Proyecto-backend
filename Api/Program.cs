using Aplication.Mapping;
using Aplication.UseCases;
using Dominio.Interfaces;
using Infraestructura.Data;
using Infraestructura.Repositorios;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

#region 1️⃣ Configuración de CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});
#endregion

#region 2️⃣ Configuración de Base de Datos (SQL Server)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"),
        b => b.MigrationsAssembly("Infraestructura")));
#endregion

#region 3️⃣ Configuración de AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));
#endregion

#region 4️⃣ Inyección de dependencias (Repositorios)
builder.Services.AddScoped<IClienteRepositorio, ClienteRepositorio>();
builder.Services.AddScoped<IMesaRepositorio, MesaRepositorio>();
builder.Services.AddScoped<IReservaRepositorio, ReservaRepositorio>();
builder.Services.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();
builder.Services.AddScoped<IRolRepositorio, RolRepositorio>();
builder.Services.AddScoped<IReporteRepositorio, ReporteRepositorio>();
builder.Services.AddScoped<INotificacionRepositorio, NotificacionRepositorio>();
#endregion

#region 5️⃣ Inyección de dependencias (Casos de uso / Servicios de aplicación)
builder.Services.AddScoped<RegistrarCliente>();
builder.Services.AddScoped<CrearReserva>();
builder.Services.AddScoped<ConsultarDisponibilidad>();
builder.Services.AddScoped<GenerarReportes>();
// 🔜 Futuras implementaciones: enviar notificaciones, generar reportes avanzados, etc.
#endregion

#region 6️⃣ Controladores, JSON y Swagger
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Evita errores de referencias circulares (Cliente ↔ Reserva ↔ Mesa)
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;

        // Mejora la legibilidad del JSON en Swagger
        options.JsonSerializerOptions.WriteIndented = true;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
#endregion

var app = builder.Build();

#region 7️⃣ Middleware de ejecución
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();
#endregion

#region 8️⃣ Validación de configuración de AutoMapper (solo desarrollo)
try
{
    var mapper = app.Services.GetRequiredService<IMapper>();
    mapper.ConfigurationProvider.AssertConfigurationIsValid();
    Console.WriteLine("✅ AutoMapper configurado correctamente.");
}
catch (AutoMapperConfigurationException ex)
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("⚠️ Advertencia: error en la configuración de AutoMapper.");
    Console.WriteLine(ex.Message);
    Console.ResetColor();
}
#endregion



app.Run();
