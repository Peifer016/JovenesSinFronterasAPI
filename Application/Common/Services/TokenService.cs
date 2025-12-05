using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Infraestructure.Data;
using Core.Entities; // ¡IMPORTANTE! Asegúrate de tener esta using

namespace Application.Common.Services
{
    public class TokenService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<TokenService> _logger;

        public TokenService(ApplicationDbContext context, ILogger<TokenService> logger)
        {
            _context = context;
            _logger = logger;
        }


        public async Task DesactivarTokensAnterioresAsync(string tokenActual, int idUsuario)
        {
            try
            {
                // Buscar todos los tokens activos del usuario excepto el token actual
                var tokensAnteriores = await _context.Set<UsuarioTokens>()
                    .Where(t => t.IdUsuario == idUsuario
                             && t.Activo == true
                             && t.Token != tokenActual)
                    .ToListAsync();

                if (tokensAnteriores.Any())
                {
                    foreach (var token in tokensAnteriores)
                    {
                        token.Activo = false;
                    }

                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al desactivar tokens anteriores para usuario {UsuarioId}", idUsuario);
                throw; // O manejar según tu necesidad
            }
        }

        public async Task GuardarTokenAsync(int usuarioId, string token)
        {
            try
            {
                // PRIMERO: Desactivar todos los tokens anteriores del usuario
                await DesactivarTokensAnterioresAsync(token, usuarioId);

                var usuarioToken = new UsuarioTokens
                {
                    Id = 0, 
                    IdUsuario = usuarioId,
                    Token = token,
                    Activo = true,
                    FechaCreacion = DateTime.UtcNow
                };

                _context.Set<UsuarioTokens>().Add(usuarioToken);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al guardar token para usuario {UsuarioId}", usuarioId);
                throw;
            }
        }

        public async Task<bool> ValidarTokenActivoAsync(string token, int idUsuario)
        {
            try
            {
                // Desactivar tokens anteriores y validar el actual en una sola operación
                var tokensActivos = await _context.Set<UsuarioTokens>()
                    .Where(t => t.IdUsuario == idUsuario
                             && t.Activo == true
                             && t.FechaCreacion.HasValue
                             && t.FechaCreacion.Value >= DateTime.UtcNow.AddDays(-30))
                    .ToListAsync();

                if (tokensActivos.Any())
                {
                    var tokenActual = tokensActivos.FirstOrDefault(t => t.Token == token);
                    var tokensAnteriores = tokensActivos.Where(t => t.Token != token).ToList();

                    // Desactivar tokens anteriores (sesiones previas)
                    if (tokensAnteriores.Any())
                    {
                        foreach (var tokenAnterior in tokensAnteriores)
                        {
                            tokenAnterior.Activo = false;
                        }

                        await _context.SaveChangesAsync();
                        _logger.LogInformation("Se desactivaron {Count} tokens anteriores para el usuario {UsuarioId}",
                            tokensAnteriores.Count, idUsuario);
                    }

                    return tokenActual != null;
                }

                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al validar token para usuario {UsuarioId}", idUsuario);
                return false;
            }
        }
    }
}