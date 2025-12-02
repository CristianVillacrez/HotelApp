using HotelApp.Dominio.Entidades;

namespace HotelApp.Dominio.Interfaces.Repositorios
{
    public interface IHotelRepositorio
    {
        Task<Hotel?> GetByIdAsync(int id);
        Task<List<Hotel>> GetAllAsync();
        Task<List<Hotel>> QueryFilterAsync(string? nombre, string? ciudad, int? minEstrellas, int? maxEstrellas);
        Task AddAsync(Hotel hotel);
        Task UpdateAsync(Hotel hotel);
        Task DeleteAsync(Hotel hotel);
    }
}


