using Microsoft.EntityFrameworkCore;
using VendaVeiculos.Api.Data;
using VendaVeiculos.Api.Repositories;
using VendaVeiculos.Api.Repositories.Interfaces;
using VendaVeiculos.Api.Services;
using VendaVeiculos.Api.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Controllers e Swagger para testar os endpoints
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Lê a connection string do appsettings.json e configura o SQLite
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));  // Diz para o ORM utilizar o SQLite como banco de dados.

// Injeção de dependência com AddScoped (uma instância por requisição HTTP)
builder.Services.AddScoped<IMarcaRepository, MarcaRepository>(); // aqui a IMarcaRepository conhece a implementãção MarcaRepository, MarcaRepository conhece a IMarcaRepository. Fazendo que a controller não precise conhecer a implementação, apenas a interface.
builder.Services.AddScoped<IVeiculoRepository, VeiculoRepository>();
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<IVendaRepository, VendaRepository>();

builder.Services.AddScoped<IMarcaService, MarcaService>(); // Quanto o Conttroller pedir uma instância de IMarcaService, o .NET vai injetar uma instância de MarcaService. MarcaService conhece a IMarcaRepository, mas a controller não precisa conhecer a implementação, apenas a interface.
builder.Services.AddScoped<IVeiculoService, VeiculoService>();
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddScoped<IVendaService, VendaService>();

var app = builder.Build();

// Habilita o Swagger em ambiente de desenvolvimento
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();