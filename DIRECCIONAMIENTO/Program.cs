using DIRECCIONAMIENTO.Models.Entities;
using DIRECCIONAMIENTO.Repositories;
using DIRECCIONAMIENTO.Service;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddScoped<DireccionamientoService>();
builder.Services.AddScoped<DireccionamientoContext>();
builder.Services.AddScoped(typeof(Repository<>));
var app = builder.Build();

app.UseFileServer();

app.MapControllers();

app.Run();
