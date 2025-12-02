
using HotelApp.Aplicacion.DTOs;

namespace HotelApp.Aplicacion.Interfaces
{
    public interface ICRUDHotelServicio
    {
        Task CreateAsync(HotelDto dto);
        Task UpdateAsync(int id, HotelDto dto);
        Task DeleteAsync(int id);
    }
}
