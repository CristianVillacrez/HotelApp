using FluentAssertions;
using HotelApp.Aplicacion.Excepciones;
using HotelApp.Aplicacion.Servicios;
using HotelApp.Dominio.Entidades;
using HotelApp.Dominio.Interfaces.Repositorios;
using Moq;

namespace HotelApp.Tests.Servicios
{
    public class QueryHotelServicioTests
    {
        private readonly Mock<IHotelRepositorio> _hotelRepositorioMock;
        private readonly QueryHotelServicio _service;

        public QueryHotelServicioTests()
        {
            _hotelRepositorioMock = new Mock<IHotelRepositorio>();
            _service = new QueryHotelServicio(_hotelRepositorioMock.Object);
        }

        // --------------------
        // GetByID
        // --------------------

        [Fact]
        public async Task GetByIdAsync_DeberiaRetornarHotel_CuandoHotelExista()
        {
            // Arrange
            var hotel = new Hotel
            {
                Id = 1,
                Nombre = "Hotel Central",
                Direccion = "Calle 123",
                Ciudad = "Bogotá",
                Estrellas = 4
            };

            _hotelRepositorioMock
                .Setup(r => r.GetByIdAsync(hotel.Id))
                .ReturnsAsync(hotel);

            // Act
            var result = await _service.GetByIdAsync(hotel.Id);

            // Assert
            result.Should().NotBeNull();
            result.Id.Should().Be(hotel.Id);
            result.Nombre.Should().Be(hotel.Nombre);
            result.Ciudad.Should().Be(hotel.Ciudad);
            result.Estrellas.Should().Be(hotel.Estrellas);
        }

        [Fact]
        public async Task GetByIdAsync_DeberiaLanzarExcepcion_CuandoHotelNoExista()
        {
            // Arrange
            _hotelRepositorioMock
                .Setup(r => r.GetByIdAsync(It.IsAny<int>()))
                .ReturnsAsync((Hotel?)null);

            // Act
            Func<Task> act = async () =>
                await _service.GetByIdAsync(1);

            // Assert
            await act.Should()
                .ThrowAsync<AppException>()
                .WithMessage("El hotel no existe");
        }

        // --------------------
        // GetAll
        // --------------------

        [Fact]
        public async Task GetAllAsync_DeberiaRetornarTodosLosHoteles()
        {
            // Arrange
            var hoteles = new List<Hotel>
        {
            new Hotel
            {
                Id = 1,
                Nombre = "Hotel A",
                Direccion = "Dir A",
                Ciudad = "Bogotá",
                Estrellas = 3
            },
            new Hotel
            {
                Id = 2,
                Nombre = "Hotel B",
                Direccion = "Dir B",
                Ciudad = "Medellín",
                Estrellas = 5
            }
        };

            _hotelRepositorioMock
                .Setup(r => r.GetAllAsync())
                .ReturnsAsync(hoteles);

            // Act
            var result = await _service.GetAllAsync();

            // Assert
            result.Should().HaveCount(2);
            result.Select(h => h.Id).Should().Contain(new[] { 1, 2 });
        }

        [Fact]
        public async Task GetAllAsync_DeberiaRetornarListaVacia_CuandoNoExistanHoteles()
        {
            // Arrange
            _hotelRepositorioMock
                .Setup(r => r.GetAllAsync())
                .ReturnsAsync(new List<Hotel>());

            // Act
            var result = await _service.GetAllAsync();

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEmpty();
        }

        // --------------------
        // QueryFilter
        // --------------------

        [Fact]
        public async Task QueryFilterAsync_DeberiaRetornarHotelesFiltrados()
        {
            // Arrange
            var hoteles = new List<Hotel>
        {
            new Hotel
            {
                Id = 1,
                Nombre = "Hotel Playa",
                Ciudad = "Cartagena",
                Estrellas = 5
            }
        };

            _hotelRepositorioMock
                .Setup(r => r.QueryFilterAsync("Playa", "Cartagena", 4, 5))
                .ReturnsAsync(hoteles);

            // Act
            var result = await _service.QueryFilterAsync(
                "Playa", "Cartagena", 4, 5);

            // Assert
            result.Should().HaveCount(1);
            result.First().Nombre.Should().Be("Hotel Playa");
            result.First().Ciudad.Should().Be("Cartagena");
            result.First().Estrellas.Should().Be(5);
        }

        [Fact]
        public async Task QueryFilterAsync_DeberiaRetornarListaVacia_CuandoNoHayResultados()
        {
            // Arrange
            _hotelRepositorioMock
                .Setup(r => r.QueryFilterAsync(
                    It.IsAny<string?>(),
                    It.IsAny<string?>(),
                    It.IsAny<int?>(),
                    It.IsAny<int?>()))
                .ReturnsAsync(new List<Hotel>());

            // Act
            var result = await _service.QueryFilterAsync(
                null, null, null, null);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEmpty();
        }
    }
}