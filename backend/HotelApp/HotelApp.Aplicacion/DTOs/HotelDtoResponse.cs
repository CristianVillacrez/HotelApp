
namespace HotelApp.Aplicacion.DTOs
{
    public class HotelDtoResponse
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string Direccion { get; set; } = null!;
        public string Ciudad { get; set; } = null!;
        public int Estrellas { get; set; }
    }
}

