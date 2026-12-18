using System.Text;
using br.com.conexao_solidaria.UsuarioService.Application.Abstractions;
using br.com.conexao_solidaria.UsuarioService.Application.ApplicationService;
using br.com.conexao_solidaria.UsuarioService.Application.ApplicationServices;
using br.com.conexao_solidaria.UsuarioService.Application.DTOs;
using br.com.conexao_solidaria.UsuarioService.Domain.Repositories;
using br.com.conexao_solidaria.UsuarioService.Infrastructure;
using br.com.conexao_solidaria.UsuarioService.Infrastructure.Persistence;
using br.com.conexao_solidaria.UsuarioService.Infrastructure.Persistence.Repositories;
using br.com.conexao_solidaria.UsuarioService.Infrastructure.Services;
using br.com.conexao_solidaria.UsuarioService.WebAPI.Middlewares;
using br.com.conexao_solidaria.UsuarioService.WebAPI.SetUp;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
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
builder.Services.AddDbContext<UsuarioDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

// Repositories & Persistence
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// ApplicationServices
builder.Services.AddScoped<IIdentityService, IdentityService>();
builder.Services.AddScoped<ITokenService, JwtTokenService>();

builder.Services.AddScoped<AuthApplicationService>();
builder.Services.AddScoped<UsuarioApplicationService>();

// Identity
builder.Services.AddIdentity<IdentityUser, IdentityRole>(option =>
    {
        option.Password.RequireUppercase = true;
        option.Password.RequireLowercase = true;
        option.Password.RequireDigit = true;
        option.Password.RequireNonAlphanumeric = true;
        option.Password.RequiredLength = 8;
        option.User.RequireUniqueEmail = true;
    })
    .AddEntityFrameworkStores<UsuarioDbContext>()
    .AddApiEndpoints();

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

// Authorization
builder.Services.AddAuthorization();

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

var auth = app.MapGroup("/auth").WithTags("Auth");

auth.MapPost("/signup", async (
    AuthApplicationService service,
    [FromBody] SignUpRequest request,
    CancellationToken ct) =>
{
    var resultado = await service.SignUpAsync(request, ct);

    return resultado.EhSucesso
         ? Results.CreatedAtRoute(
             routeName: "ObterUsuarioPorId",
             routeValues: new { id = resultado.Valor.Id },
             value: resultado.Valor)
         : Results.BadRequest(resultado);
});

auth.MapPost("/signin", async (
    AuthApplicationService service,
    [FromBody] SignInRequest request,
    CancellationToken ct) =>
{
    var resultado = await service.SignInAsync(request, ct);

    return resultado.EhSucesso
        ? Results.Ok(resultado.Valor)
        : Results.BadRequest(resultado);
});

var user = app.MapGroup("/usuario").WithTags("Usuario");

user.MapGet("/{id}", async (
    UsuarioApplicationService service,
    [FromRoute] string id,
    CancellationToken ct) =>
{
    var resultado = await service.ObterUsuarioPorId(id, ct);

    return resultado.EhSucesso
        ? Results.Ok(resultado.Valor)
        : Results.BadRequest(resultado);
}).WithName("ObterUsuarioPorId");

app.Run();
