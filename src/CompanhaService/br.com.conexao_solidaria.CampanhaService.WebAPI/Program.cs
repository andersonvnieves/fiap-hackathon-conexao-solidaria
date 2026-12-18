using System.Text;
using br.com.conexao_solidaria.CampanhaService.Application.Abstractions;
using br.com.conexao_solidaria.CampanhaService.Application.ApplicationServices;
using br.com.conexao_solidaria.CampanhaService.Application.DTOs;
using br.com.conexao_solidaria.CampanhaService.Domain.Enums;
using br.com.conexao_solidaria.CampanhaService.Domain.Repositories;
using br.com.conexao_solidaria.CampanhaService.Infrastructure;
using br.com.conexao_solidaria.CampanhaService.Infrastructure.Identity;
using br.com.conexao_solidaria.CampanhaService.Infrastructure.Persistence;
using br.com.conexao_solidaria.CampanhaService.Infrastructure.Persistence.Repositories;
using br.com.conexao_solidaria.CampanhaService.WebAPI.Middlewares;
using br.com.conexao_solidaria.CampanhaService.WebAPI.SetUp;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Logging
builder.Logging.ClearProviders();
builder.Logging.AddSimpleConsole(options =>
{
    options.IncludeScopes = true;
    options.SingleLine = true;
    options.TimestampFormat = "yyyy-MM-ddTHH:mm:ss.fffzzz ";
});

// Settings
builder.Services.Configure<JwtTokenSettings>(builder.Configuration.GetSection("Jwt"));

// Add services to the container.
builder.Services.AddDbContext<CampanhaDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

// Repositories & Persistence
builder.Services.AddScoped<ICampanhaRepository, CampanhaRepository>();
builder.Services.AddScoped<IIntencaoDoacaoRepository, IntencaoDoacaoRepository>();

// ApplicationServices
builder.Services.AddScoped<CampanhaApplicationService>();
builder.Services.AddScoped<IntencaoDoacaoApplicationService>();

// Authentication
var jwtKey = builder.Configuration["Jwt:Key"];
if (string.IsNullOrWhiteSpace(jwtKey))
    throw new InvalidOperationException("Configuração 'Jwt:Key' não encontrada ou vazia.");

builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters()
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            NameClaimType = JwtRegisteredClaimNames.Name,
            RoleClaimType = "role"
        };
    });

//Authorization
builder.Services.AddHttpContextAccessor();
builder.Services.AddAuthorization();
builder.Services.AddScoped<ICurrentUser, JwtCurrentUser>();


// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Migrations and Seeds
await app.InicializarBancoDeDadosAsync();

// Middlewares
app.UseRequestLoggingMiddleware();
app.UseErrorHandlingMiddleware();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

var campanha = app.MapGroup("/campanha").WithTags("Campanha");

campanha.MapGet("/", async (
        CampanhaApplicationService service,
        [FromQuery] string? busca = null,
        [FromQuery] StatusCampanha? status = null,
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanhoPagina = 20,
        [FromQuery] string? ordenarPor = null,
        [FromQuery] bool descendente = false,
        CancellationToken ct = default) =>
    {
        var request = new ListarCampanhasRequest
        {
            Busca = busca,
            Status = status,
            Pagina = pagina,
            TamanhoPagina = tamanhoPagina,
            OrdenarPor = ordenarPor,
            Descendente = descendente
        };

        var resultado = await service.ListarCampanhasAsync(request, ct);

        return resultado.EhSucesso
            ? Results.Ok(resultado.Valor)
            : Results.BadRequest(resultado);
    })
    .WithName("ListarCampanhas")
    .RequireAuthorization(p => p.RequireRole(nameof(PerfilContaUsuario.Gestor)));

campanha.MapGet("/{id}", async (
        CampanhaApplicationService service,
        [FromRoute] string id,
        CancellationToken ct) =>
    {
        var resultado = await service.ObterCampanhaPorIdAsync(id, ct);

        return resultado.EhSucesso
            ? Results.Ok(resultado.Valor)
            : Results.BadRequest(resultado);
    })
    .WithName("ObterCampanhaPorId")
    .RequireAuthorization(p => p.RequireRole(nameof(PerfilContaUsuario.Gestor)));

campanha.MapGet("/portal-transparencia", async (
        CampanhaApplicationService service,
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanhoPagina = 20,
        [FromQuery] string? ordenarPor = null,
        [FromQuery] bool descendente = false,
        CancellationToken ct = default) =>
    {
        var request = new PaginacaoRequest
        {
            Pagina = pagina,
            TamanhoPagina = tamanhoPagina,
            OrdenarPor = ordenarPor,
            Descendente = descendente
        };

        var resultado = await service.ListarCampanhasAtivasAsync(request, ct);

        return resultado.EhSucesso
            ? Results.Ok(resultado.Valor)
            : Results.BadRequest(resultado);
    })
    .WithName("ObterCampanhasAtivas");

campanha.MapPost("/", async (
        CampanhaApplicationService service,
        [FromBody] CriarCampanhaRequest request,
        CancellationToken ct) =>
    {
        var resultado = await service.CriarCampanhaAsync(request, ct);

        return resultado.EhSucesso
            ? Results.CreatedAtRoute(
                routeName: "ObterCampanhaPorId",
                routeValues: new { id = resultado.Valor.Id },
                value: resultado.Valor)
            : Results.BadRequest(resultado);
    })
    .WithName("CriarCampanha")
    .RequireAuthorization(p => p.RequireRole(nameof(PerfilContaUsuario.Gestor)));

var doacao = app.MapGroup("/intencao-doacao").WithTags("IntencaoDoacao");

doacao.MapPost("/", async (
        IntencaoDoacaoApplicationService service,
        [FromBody] CriarIntencaoDoacaoRequest request,
        CancellationToken ct) =>
    {
        var resultado = await service.CriarIntencaoDoacaoAsync(request, ct);

        return resultado.EhSucesso
            ? Results.Ok(resultado.Valor)
            : Results.BadRequest(resultado);
    })
    .WithName("CriarIntencaoDoacao")
    .RequireAuthorization(p => p.RequireRole(nameof(PerfilContaUsuario.Doador)));

app.Run();
