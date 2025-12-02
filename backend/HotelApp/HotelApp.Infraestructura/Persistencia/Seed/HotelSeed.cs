
using HotelApp.Dominio.Entidades;
using HotelApp.Infraestructura.Persistencia.Contexto;
using Microsoft.EntityFrameworkCore;

namespace HotelApp.Infraestructura.Persistencia.Seed
{
    public static class hoteleseed
    {
        public static async Task SeedAsync(HotelDbContext context)
        {
            if (await context.Hoteles.AnyAsync())
                return;


            var hoteles = new List<Hotel>()
        {
            new Hotel{Id= 1,Nombre="Hotel Central", Direccion="Av. Principal 123",Ciudad="Cali",Estrellas= 4 },
            new Hotel{Id= 2,Nombre="Hotel Maya", Direccion="calle 4 # 7",Ciudad="Bogota",Estrellas= 3 },
            new Hotel{Id= 3,Nombre="Hotel del Mar", Direccion="Km 4 via al mar",Ciudad="Barranquilla",Estrellas= 5 },
            new Hotel{Id= 4,Nombre="Hotel Plaza", Direccion="Av. Americas # 33",Ciudad="Medellin",Estrellas= 3},
            new Hotel{Id= 5,Nombre="Hotel Granada", Direccion="Carrera 45 # 21",Ciudad="Bogota",Estrellas= 4 },

        };

            context.Hoteles.AddRange(hoteles);
            await context.SaveChangesAsync();
        }
    }
}
