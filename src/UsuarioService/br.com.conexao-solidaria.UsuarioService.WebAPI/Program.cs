using System.Security.Claims;
using System.Text;
using br.com.conexao_solidaria.UsuarioService.Application.Auth;
using br.com.conexao_solidaria.UsuarioService.Domain.Repositories;
using br.com.conexao_solidaria.UsuarioService.Infrastructure.Persistence;
using br.com.conexao_solidaria.UsuarioService.Infrastructure.Persistence.Repositories;
using br.com.conexao_solidaria.UsuarioService.WebAPI.Middlewares;
using br.com.conexao_solidaria.UsuarioService.WebAPI.Settings;
using br.com.conexao_solidaria.UsuarioService.WebAPI.SetUp;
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
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repositories
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();

// ApplicationServices
builder.Services.AddScoped<AuthApplicationService>();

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
builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = "Bearer";
        options.DefaultChallengeScheme = "Bearer";
    })
    .AddJwtBearer("Bearer", options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters()
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])),
            NameClaimType = JwtRegisteredClaimNames.Name,
            RoleClaimType = ClaimTypes.Role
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

var auth = app.MapGroup("/auth").WithTags("Auth");

auth.MapPost("/signup", async (
    AuthApplicationService service,
    [FromBody] SignUpRequest request,
    CancellationToken ct) =>
{
    var resultado = await service.SignUpAsync(request, ct);

    return resultado.EhSucesso
        ? Results.Created("", resultado.Valor)
        : Results.Ok(resultado.Erros);
});

auth.MapPost("/signin", async (
    AuthApplicationService service,
    [FromBody] SignInRequest request,
    CancellationToken ct) =>
{
    var resultado = await service.SignInAsync(request, ct);

    return resultado.EhSucesso
        ? Results.Ok(resultado.Valor)
        : Results.Ok(resultado.Erros);
});

app.Run();

//TODO: Criar UseCases para Usuario, trocar,senha, mudar detalhes do perfil e tals.