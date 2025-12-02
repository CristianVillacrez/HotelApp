using HotelApp.Aplicacion.DTOs;
using HotelApp.Aplicacion.Excepciones;
using HotelApp.Aplicacion.Interfaces;
using HotelApp.Dominio.Entidades;
using HotelApp.Dominio.Interfaces.Repositorios;

namespace HotelApp.Aplicacion.Servicios
{
    public class CRUDHotelServicio : ICRUDHotelServicio
    {
        private readonly IHotelRepositorio _hotelRepositorio;

        public CRUDHotelServicio(IHotelRepositorio hotelRepositorio)
        {
            _hotelRepositorio = hotelRepositorio;
        }
        public async Task CreateAsync(HotelDto dto)
        {
            var newHotel = new Hotel()
            {
                Nombre = dto.Nombre,
                Direccion = dto.Direccion,
                Ciudad = dto.Ciudad,
                Estrellas = dto.Estrellas,
                CreatedAt = DateTime.Now
            };
            await _hotelRepositorio.AddAsync(newHotel);
        }

        public async Task UpdateAsync(int id, HotelDto dto)
        {
            var hotel = await _hotelRepositorio.GetByIdAsync(id);
            if (hotel is null) throw new AppException("El hotel  no existe");
            if (dto.Estrellas is < 1 or > 5) throw new AppException("Las estrellas deben estar entre 1 y 5");

            hotel.Nombre = dto.Nombre ?? hotel.Nombre;
            hotel.Direccion = dto.Direccion ?? hotel.Direccion;
            hotel.Ciudad = dto.Ciudad ?? hotel.Ciudad;
            hotel.Estrellas = dto.Estrellas;
            hotel.UpdatedAt = DateTime.Now;

            await _hotelRepositorio.UpdateAsync(hotel);
        }

        public async Task DeleteAsync(int id)
        {
            var hotel = await _hotelRepositorio.GetByIdAsync(id);
            if (hotel is null) throw new AppException("El hotel  no existe");

            await _hotelRepositorio.DeleteAsync(hotel);
        }
    }
}
