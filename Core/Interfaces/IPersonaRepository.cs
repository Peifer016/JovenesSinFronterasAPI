using Core.Entities;

namespace Core.Interfaces
{
    public interface IPersonaRepository: IRepository<Persona>
    {
        Task<Persona?> GetByEmailAsync(string email);
        Task<IEnumerable<Persona>> GetByNombreAsync(string nombre);
    }
}