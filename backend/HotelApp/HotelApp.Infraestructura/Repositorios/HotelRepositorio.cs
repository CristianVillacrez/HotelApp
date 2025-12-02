using HotelApp.Dominio.Entidades;
using HotelApp.Dominio.Interfaces.Repositorios;
using HotelApp.Infraestructura.Persistencia.Contexto;
using Microsoft.EntityFrameworkCore;

namespace HotelApp.Infraestructura.Repositorios
{
    public class HotelRepositorio : IHotelRepositorio
    {

        private readonly HotelDbContext _context;

        public HotelRepositorio(HotelDbContext context)
        {
            _context = context;
        }

        public async Task<Hotel?> GetByIdAsync(int id)
        {
            return await _context.Hoteles.FindAsync(id);
        }

        public async Task<List<Hotel>> GetAllAsync()
        {
            return await _context.Hoteles.ToListAsync();
        }

        public async Task<List<Hotel>> QueryFilterAsync(string? nombre, string? ciudad, int? minEstrellas, int? maxEstrellas)
        {
            return await _context.Hoteles
                .AsNoTracking()
                .Where(h => string.IsNullOrEmpty(nombre) || h.Nombre.ToLower().Contains(nombre.ToLower()))
                .Where(h => string.IsNullOrEmpty(ciudad) || h.Ciudad.ToLower().Contains(ciudad.ToLower()))
                .Where(h => !minEstrellas.HasValue || h.Estrellas >= minEstrellas)
                .Where(h => !maxEstrellas.HasValue || h.Estrellas <= maxEstrellas)
                .ToListAsync();
        }

        public async Task AddAsync(Hotel hotel)
        {
            _context.Hoteles.Add(hotel);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Hotel hotel)
        {
            _context.Hoteles.Update(hotel);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Hotel hotel)
        {
            _context.Hoteles.Remove(hotel);
            await _context.SaveChangesAsync();
        }
    }
}

