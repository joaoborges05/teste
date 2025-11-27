using Microsoft.AspNetCore.Mvc;
using ConsumodeAguas.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using System.Numerics;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDbContext>();

builder.Services.AddCors(options =>
    options.AddPolicy("Acesso Total",
        configs => configs
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod())
);
var app = builder.Build();

///api/consumo/cadastrar
   app.MapPost("/api/consumo/cadastrar", ([FromBody] ConsumoAgua consumoAgua, [FromServices] AppDbContext context) =>
{
    ConsumoAgua? resultadoConsumo = context.ConsumosDeAgua.FirstOrDefault(x => x.Mes == consumoAgua.Mes && x.Ano == consumoAgua.Ano && x.Cpf == consumoAgua.Cpf);
    if (resultadoConsumo != null)
    {
        return Results.Conflict("Consumo já registrado!");

    }
    if (consumoAgua.Mes > 12 || consumoAgua.Mes < 1 || consumoAgua.Ano < 2000 || consumoAgua.M3Consumidos < 0)
    {
        return Results.Conflict("Dados inválidos!");
    }

    var ConsumoFaturado = CalcConsumoFaturado(consumoAgua.m3consumidos);
        
    

     context.ConsumoAguas.Add(consumoAgua!);
    context.SaveChanges();
    return Results.Ok(consumoAgua);
}



app.Run();
