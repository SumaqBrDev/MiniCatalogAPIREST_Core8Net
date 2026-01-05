
using FluentValidation.AspNetCore;
using FluentValidation;
using MiniCatalogo.Application.DTOs;
using Microsoft.OpenApi.Models;
using MiniCatalogo.Application.Validators;
using MiniCatalogo.Domain.Entities;
using MiniCatalogo.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IRepository<Categoria>, CategoriaRepository>();
builder.Services.AddSingleton<ProdutoRepository>();
builder.Services.AddSingleton<IRepository<Produto>>(sp => sp.GetRequiredService<ProdutoRepository>());
builder.Services.AddSingleton<IProdutoRepository>(sp => sp.GetRequiredService<ProdutoRepository>());


builder.Services.AddControllers();
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();
builder.Services.AddTransient<IValidator<ProdutoCreateDto>, ProdutoCreateDtoValidator>();
builder.Services.AddTransient<IValidator<CategoriaCreateDto>, CategoriaCreateDtoValidator>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c => c.SwaggerDoc("v1", new OpenApiInfo { Title = "MiniCatalogo API", Version = "v1" }));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
