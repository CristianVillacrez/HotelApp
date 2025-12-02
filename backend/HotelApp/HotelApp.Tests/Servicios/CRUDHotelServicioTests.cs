
using FluentAssertions;
using HotelApp.Aplicacion.DTOs;
using HotelApp.Aplicacion.Excepciones;
using HotelApp.Aplicacion.Servicios;
using HotelApp.Dominio.Entidades;
using HotelApp.Dominio.Interfaces.Repositorios;
using Moq;

namespace HotelApp.Tests.Servicios
{
    public class CRUDHotelServicioTests
    {

        private readonly Mock<IHotelRepositorio> _hotelRepositorioMock;
        private readonly CRUDHotelServicio _service;

        public CRUDHotelServicioTests()
        {
            _hotelRepositorioMock = new Mock<IHotelRepositorio>();
            _service = new CRUDHotelServicio(_hotelRepositorioMock.Object);
        }

        // --------------------
        // CREATE
        // --------------------

        [Fact]
        public async Task CreateAsync_DeberiaCrearHotel()
        {
            // Arrange
            var dto = new HotelDto
            {
                Nombre = "Hotel Test",
                Direccion = "Calle 123",
                Ciudad = "Bogotá",
                Estrellas = 4
            };

            // Act
            await _service.CreateAsync(dto);

            // Assert
            _hotelRepositorioMock.Verify(r =>
                r.AddAsync(It.Is<Hotel>(h =>
                    h.Nombre == dto.Nombre &&
                    h.Direccion == dto.Direccion &&
                    h.Ciudad == dto.Ciudad &&
                    h.Estrellas == dto.Estrellas &&
                    h.CreatedAt != default
                )), Times.Once);
        }

        // --------------------
        // UPDATE
        // --------------------

        [Fact]
        public async Task UpdateAsync_DeberiaActualizarHotel_CuandoHotelExista()
        {
            // Arrange
            var hotel = new Hotel
            {
                Id = 1,
                Nombre = "Hotel Americas",
                Direccion = "Calle 25",
                Ciudad = "Cali",
                Estrellas = 3
            };

            var dto = new HotelDto
            {
                Nombre = "Nuevo Hotel",
                Direccion = "Carrrea 6",
                Ciudad = "Barranquilla",
                Estrellas = 5
            };

            _hotelRepositorioMock
                .Setup(r => r.GetByIdAsync(hotel.Id))
                .ReturnsAsync(hotel);

            // Act
            await _service.UpdateAsync(hotel.Id, dto);

            // Assert
            hotel.Nombre.Should().Be(dto.Nombre);
            hotel.Direccion.Should().Be(dto.Direccion);
            hotel.Ciudad.Should().Be(dto.Ciudad);
            hotel.Estrellas.Should().Be(dto.Estrellas);
            
            _hotelRepositorioMock.Verify(r =>
                r.UpdateAsync(hotel), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_DeberiaLanzarExcepcion_CuandoHotelNoExista()
        {
            // Arrange
            _hotelRepositorioMock
                .Setup(r => r.GetByIdAsync(It.IsAny<int>()))
                .ReturnsAsync((Hotel?)null);

            // Act
            Func<Task> act = async () =>
                await _service.UpdateAsync(1, new HotelDto());

            // Assert
            await act.Should()
                .ThrowAsync<AppException>()
                .WithMessage("El hotel  no existe");
        }

        [Fact]
        public async Task UpdateAsync_DeberiaLanzarExcepcion_CuandoEstrellasSeanMenorAUno()
        {
            // Arrange
            var hotel = new Hotel { Id = 1 };

            var dto = new HotelDto { Estrellas = 0 };

            _hotelRepositorioMock
                .Setup(r => r.GetByIdAsync(hotel.Id))
                .ReturnsAsync(hotel);

            // Act
            Func<Task> act = async () =>
                await _service.UpdateAsync(hotel.Id, dto);

            // Assert
            await act.Should()
                .ThrowAsync<AppException>()
                .WithMessage("Las estrellas deben estar entre 1 y 5");
        }

        [Fact]
        public async Task UpdateAsync_DeberiaLanzarExcepcion_CuandoEstrellasMayoresACinco()
        {
            // Arrange
            var hotel = new Hotel { Id = 1 };
            var dto = new HotelDto { Estrellas = 6 };

            _hotelRepositorioMock
                .Setup(r => r.GetByIdAsync(hotel.Id))
                .ReturnsAsync(hotel);

            // Act
            Func<Task> act = async () =>
                await _service.UpdateAsync(hotel.Id, dto);

            // Assert
            await act.Should()
                .ThrowAsync<AppException>()
                .WithMessage("Las estrellas deben estar entre 1 y 5");
        }

        // --------------------
        // DELETE
        // --------------------

        [Fact]
        public async Task DeleteAsync_DeberiaBorrarHotel_CuandoExiste()
        {
            // Arrange
            var hotel = new Hotel { Id = 1 };

            _hotelRepositorioMock
                .Setup(r => r.GetByIdAsync(hotel.Id))
                .ReturnsAsync(hotel);

            // Act
            await _service.DeleteAsync(hotel.Id);

            // Assert
            _hotelRepositorioMock.Verify(r =>
                r.DeleteAsync(hotel), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_DeberiaLanzarExcepcion_CuandoHotelNoExiste()
        {
            // Arrange
            _hotelRepositorioMock
                .Setup(r => r.GetByIdAsync(It.IsAny<int>()))
                .ReturnsAsync((Hotel?)null);

            // Act
            Func<Task> act = async () =>
                await _service.DeleteAsync(1);

            // Assert
            await act.Should()
                .ThrowAsync<AppException>()
                .WithMessage("El hotel  no existe");
        }
    }
}