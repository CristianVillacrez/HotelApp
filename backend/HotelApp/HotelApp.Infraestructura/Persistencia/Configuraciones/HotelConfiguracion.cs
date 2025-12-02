
using HotelApp.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelApp.Infraestructura.Persistencia.Configuraciones
{
    public class HotelConfiguracion : IEntityTypeConfiguration<Hotel>
    {
        public void Configure(EntityTypeBuilder<Hotel> builder)
        {
            builder.ToTable("Hoteles");

            builder.HasKey(h => h.Id);

            builder.Property(h => h.Nombre)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(h => h.Direccion)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(h => h.Ciudad)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(h => h.Estrellas)
                .IsRequired();


        }
    }
}