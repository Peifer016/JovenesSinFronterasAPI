using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Application.Common.Interfaces;
using Application.Common.Models;
using Application.Common.Security;
using Application.Features.DTOs.Auth;
using Application.Features.Services;
using Core.Entities;
using Core.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;

namespace Application.Common.Services
{
    public class AuthServices : IAuthServices
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IPersonaRepository _personaRepository;
        private readonly IConfiguration _configuration;
        private readonly ILogger<PersonaService> _logger;
        private readonly IPasswordHasher _passwordHasher; // 🔐 Nuevo
        private readonly TokenService _tokenService; // 🔐 Nuevo

        public AuthServices(IUsuarioRepository usuarioRepository, IPersonaRepository personaRepository, 
        IConfiguration configuration, ILogger<PersonaService> logger, IPasswordHasher passwordHasher, TokenService tokenService)
        {
            _usuarioRepository = usuarioRepository;
            _personaRepository = personaRepository;
            _configuration = configuration;
            _logger = logger;
            _passwordHasher = passwordHasher; // 🔐 Asignar
            _tokenService = tokenService;
        }

        public async Task<BaseResponse<LoginResponse>> LoginAsync(LoginRequest request)
        {
            var response = new BaseResponse<LoginResponse>();
            try
            {
                var usuario = await _usuarioRepository.GetByNombreUsuarioAsync(request.NombreUsuario);

                if (usuario == null)
                {
                    response.ErrorMessage = "Usuario o contraseña incorrectos";
                    return response;
                }

                // 🔐 Verificar contraseña con hash
                if (!_passwordHasher.VerifyPassword(usuario.Contrasena, request.Contrasena))
                {
                    response.ErrorMessage = "Usuario o contraseña incorrectos";
                    return response;
                }

                // 🔐 Generar nuevo token JWT
                var nuevoToken = GenerateJwtToken(usuario);

                // 💾 Guardar el token en la base de datos (esto ya desactiva tokens anteriores automáticamente)
                await _tokenService.GuardarTokenAsync(usuario.Id, nuevoToken);


                var durationMinutes = _configuration.GetValue<int>("Jwt:DurationInMinutes", 120);
                var expira = durationMinutes;

                var persona = await _personaRepository.GetAsync(usuario.IdPersona);

                response.Data = new LoginResponse
                {
                    Token = nuevoToken,
                    UsuarioId = usuario.Id,
                    NombrePersona = persona?.Nombre,
                    Expira = expira
                };
                response.Success = true;
                response.Message = "Login exitoso";
            }
            catch (Exception ex)
            {
                response.ErrorMessage = "Ocurrió un error durante el login.";
                _logger.LogError(ex, "{ErrorMessage} {Message}", response.ErrorMessage, ex.Message);
            }
            return response;
        }


        public async Task<BaseResponse<LoginResponse>> RegisterAsync(RegisterRequest request)
        {
            var response = new BaseResponse<LoginResponse>();
            try
            {

                // Verificar si el email ya existe
                var personaExistente = await _personaRepository.GetByEmailAsync(request.Email);
                if (personaExistente != null)
                {
                    response.ErrorMessage = "El email ya está registrado";
                    return response;
                }

                // Crear persona con TODOS los campos
                var persona = new Persona
                {
                    Nombre = request.Nombre.Trim(),
                    Apellido = request.Apellido.Trim(),
                    Email = request.Email.Trim().ToLower(),
                    Telefono = request.Telefono.Trim(),
                    Direccion = request.Direccion.Trim(),
                    FechaCreacion = DateTime.UtcNow
                };

                var personaId = await _personaRepository.AddAsync(persona);

                // 🔐 Hashear la contraseña antes de guardar
                var contrasenaHasheada = _passwordHasher.HashPassword(request.Contrasena);

                // Crear usuario
                var usuario = new Usuario
                {
                    NombreUsuario = request.Email.Trim(),
                    Contrasena = contrasenaHasheada, // Recuerda hashear después
                    IdPersona = personaId,
                    FechaCreacion = DateTime.UtcNow,
                    Activo = true
                };

                var usuarioId = await _usuarioRepository.AddAsync(usuario);

                var durationMinutes = _configuration.GetValue<int>("Jwt:DurationInMinutes", 120);
                var expira = durationMinutes;

                response.Data = new LoginResponse
                {
                    Token = GenerateJwtToken(usuario),
                    UsuarioId = usuarioId,
                    NombrePersona = persona.Nombre,
                    Expira = expira
                };
                response.Success = true;
                response.Message = "Usuario registrado exitosamente";
            }
            catch (Exception ex)
            {
                response.ErrorMessage = "Ocurrió un error durante el registro.";
                _logger.LogError(ex, "{ErrorMessage} {Message}", response.ErrorMessage, ex.Message);
            }
            return response;
        }

        public string GenerateJwtToken(Usuario usuario)
        {
            // Obtener valores desde la configuración (que ahora viene del .env)
            var jwtKey = _configuration["Jwt:Key"]
                        ?? throw new InvalidOperationException("JWT Key no configurada");

            var jwtIssuer = _configuration["Jwt:Issuer"]
                        ?? "MyProjectAPI";

            var jwtAudience = _configuration["Jwt:Audience"]
                            ?? "MyProjectClient";

            var durationMinutes = _configuration.GetValue<int>("Jwt:DurationInMinutes", 120);

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Name, usuario.Persona?.Nombre ?? string.Empty),
                new Claim(ClaimTypes.Email, usuario.Persona?.Email ?? string.Empty),
                new Claim("IdPersona", usuario.IdPersona.ToString())
            };

            var token = new JwtSecurityToken(
                issuer: jwtIssuer,
                audience: jwtAudience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(durationMinutes), // ← Usa la duración configurada
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}