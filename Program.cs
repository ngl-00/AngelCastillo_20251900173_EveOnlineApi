using AngelCastillo_20251900173_EveOnlineApi.Features.Categorias.AppServices;
using AngelCastillo_20251900173_EveOnlineApi.Features.Categorias.DomainServices;
using AngelCastillo_20251900173_EveOnlineApi.Features.Categorias.Interfaces;
using AngelCastillo_20251900173_EveOnlineApi.Features.Naves.AppServices;
using AngelCastillo_20251900173_EveOnlineApi.Features.Naves.DomainServices;
using AngelCastillo_20251900173_EveOnlineApi.Features.Naves.Interfaces;
using AngelCastillo_20251900173_EveOnlineApi.Infrastructure.Databases;
using AngelCastillo_20251900173_EveOnlineApi.Infrastructure.Interfaces;
using AngelCastillo_20251900173_EveOnlineApi.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<EveOnlineDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ICategoriasRepository, CategoriasRepository>();
builder.Services.AddScoped<INavesRepository, NavesRepository>();

builder.Services.AddScoped<ICategoriasAppService, CategoriasAppService>();
builder.Services.AddScoped<INavesAppService, NavesAppService>();

builder.Services.AddScoped<CategoriasDomainService>();
builder.Services.AddScoped<NavesDomainService>();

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
