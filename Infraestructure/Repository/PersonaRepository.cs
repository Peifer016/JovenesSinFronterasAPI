using Core.Entities;
using Core.Interfaces;
using Infraestructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Infrastructure.Repositories
{
    public class PersonaRepository : IPersonaRepository
    {
        private readonly ApplicationDbContext _context;

        public PersonaRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Persona?> GetByEmailAsync(string email)
        {
            return await _context.Personas
                .FirstOrDefaultAsync(p => p.Email.ToLower() == email.ToLower());
        }

        public async Task<IEnumerable<Persona>> GetByNombreAsync(string nombre)
        {
            return await _context.Personas
                .Where(p => p.Nombre.ToLower().Contains(nombre.ToLower()))
                .ToListAsync();
        }

        // Implementación de los métodos de IRepository<Persona>
        public async Task<IEnumerable<Persona>> GetAsync()
        {
            return await _context.Personas.ToListAsync();
        }

        public async Task<Persona?> GetAsync(int id)
        {
            return await _context.Personas.FindAsync(id);
        }

        public async Task<IEnumerable<Persona>> FindAsync(Expression<Func<Persona, bool>> predicate)
        {
            return await _context.Personas.Where(predicate).ToListAsync();
        }

        public async Task<int> AddAsync(Persona entity)
        {
            _context.Personas.Add(entity);
            await _context.SaveChangesAsync();
            return entity.Id;
        }

        public async Task UpdateAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var persona = await _context.Personas.FindAsync(id);
            if (persona != null)
            {
                _context.Personas.Remove(persona);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Personas.AnyAsync(p => p.Id == id);
        }
    }
}