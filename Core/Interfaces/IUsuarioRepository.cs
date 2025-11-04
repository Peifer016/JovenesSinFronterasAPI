using Core.Entities;

namespace Core.Interfaces
{
    public interface IUsuarioRepository:IRepository<Usuario>
    {
        Task<Usuario?> GetByNombreUsuarioAsync(string nombreUsuario);
        Task<Usuario?> GetByPersonaIdAsync(int personaId);
    }
}