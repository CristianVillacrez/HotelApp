
using HotelApp.Aplicacion.DTOs;
using HotelApp.Aplicacion.Excepciones;
using HotelApp.Aplicacion.Interfaces;
using HotelApp.Dominio.Interfaces.Repositorios;

namespace HotelApp.Aplicacion.Servicios
{
    public class QueryHotelServicio : IQueryHotelServicio
    {
        private readonly IHotelRepositorio _hotelRepositorio;
        public QueryHotelServicio(IHotelRepositorio hotelRepositorio)
        {
            _hotelRepositorio = hotelRepositorio;
        }

        public async Task<HotelDtoResponse> GetByIdAsync(int id)
        {
            var hotel = await _hotelRepositorio.GetByIdAsync(id);
            if (hotel is null) throw new AppException("El hotel no existe");

            return new HotelDtoResponse
            {
                Id = hotel.Id,
                Nombre = hotel.Nombre,
                Direccion = hotel.Direccion,
                Ciudad = hotel.Ciudad,
                Estrellas = hotel.Estrellas
            };
        }

        public async Task<List<HotelDtoResponse>> GetAllAsync()
        {
            var hoteles = await _hotelRepositorio.GetAllAsync();

            return hoteles.Select(h => new HotelDtoResponse
            {
                Id = h.Id,
                Nombre = h.Nombre,
                Direccion = h.Direccion,
                Ciudad = h.Ciudad,
                Estrellas = h.Estrellas
            }).ToList();
        }

        public async Task<List<HotelDtoResponse>> QueryFilterAsync(string? nombre, string? ciudad, int? minEstrellas, int? maxEstrellas)
        {
            var hoteles = await _hotelRepositorio.QueryFilterAsync(nombre, ciudad, minEstrellas, maxEstrellas);

            return hoteles.Select(h => new HotelDtoResponse
            {
                Id = h.Id,
                Nombre = h.Nombre,
                Direccion = h.Direccion,
                Ciudad = h.Ciudad,
                Estrellas = h.Estrellas
            }).ToList();
        }

    }
}
