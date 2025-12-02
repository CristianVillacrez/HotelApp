
using HotelApp.Aplicacion.DTOs;

namespace HotelApp.Aplicacion.Interfaces
{
    public interface IQueryHotelServicio
    {
        Task<HotelDtoResponse> GetByIdAsync(int id);
        Task<List<HotelDtoResponse>> GetAllAsync();
        Task<List<HotelDtoResponse>> QueryFilterAsync(string? nombre, string? ciudad, int? minEstrellas, int? maxEstrellas);
    }
}
