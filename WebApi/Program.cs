using System.Text;
using Application.Common.Interfaces;
using Application.Common.Mappings;
using Application.Common.Security;
using Application.Common.Services;
using Application.Features.DTOs.Personas;
using Application.Features.DTOs.Usuarios;
using Application.Features.Services;
using Application.Features.Validators;
using Core.Interfaces;
using DotNetEnv;
using FluentValidation;
using FluentValidation.AspNetCore;
using Infraestructure.Data;
using Infrastructure.Repositories;
using Infrastructure.Repository;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

// 🔐 CARGAR .ENV PRIMERO - Esto sobrescribirá los valores por defecto si existen
Env.Load();

var builder = WebApplication.CreateBuilder(args);

// 🔥 AGREGAR variables de entorno a la configuración
builder.Configuration.AddEnvironmentVariables();

// En el backend - CORREGIR CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularDev", policy =>
    {
        policy.WithOrigins("https://precious-quokka-8f7d02.netlify.app",
                "http://localhost:4200",
                "https://myprojectapi2025-ghbeb9fcg8d4gecn.canadacentral-01azurewebsites.net")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// Usará DB_CONNECTION_STRING del .env si existe, sino tu valor por defecto
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Configurar Swagger con autenticación JWT
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "MyProject API",
        Version = "v1",
        Description = "API para MyProject"
    });

    // Configurar Swagger para usar JWT
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

// 🔐 Registrar el servicio de hasheo
builder.Services.AddScoped<IPasswordHasher, BCryptPasswordHasher>();

// Registrar AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));

// Registrar FluentValidation
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();

// Registrar validadores específicos
builder.Services.AddScoped<IValidator<PersonaRequest>, PersonaRequestValidator>();
builder.Services.AddScoped<IValidator<UsuarioRequest>, UsuarioRequestValidator>();

// Tus servicios personalizados
builder.Services.AddScoped<IAuthServices, AuthServices>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IPersonaRepository, PersonaRepository>();
builder.Services.AddScoped<IPersonaService, PersonaService>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<TokenService>();
builder.Services.AddHostedService<NeonKeepAliveService>();

// Usará las variables JWT_* del .env si existen, sino tus valores por defecto
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        var jwtKey = builder.Configuration["Jwt:Key"]
                    ?? throw new InvalidOperationException("JWT Key no está configurada");
        var jwtIssuer = builder.Configuration["Jwt:Issuer"]
                       ?? throw new InvalidOperationException("JWT Issuer no está configurado");
        var jwtAudience = builder.Configuration["Jwt:Audience"]
                         ?? throw new InvalidOperationException("JWT Audience no está configurado");

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

var app = builder.Build();

// 🔥 ORDEN CORRECTO DE MIDDLEWARES - ESTO ES LO MÁS IMPORTANTE

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "MyProject API v1");
        c.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();

// ✅ 1. PRIMERO: UseRouting
app.UseRouting();

// ✅ 2. SEGUNDO: UseCors (DESPUÉS de UseRouting, ANTES de UseAuthentication)
app.UseCors("AllowAngularDev");

// ✅ 3. TERCERO: UseAuthentication
app.UseAuthentication();

// ✅ 4. CUARTO: UseAuthorization
app.UseAuthorization();

// ✅ 5. QUINTO: MapControllers
app.MapControllers();

app.Run();