using GuarderiaManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GuarderiaManagement.Infrastructure.Persistence.Configurations;

public class PadreConfiguration : IEntityTypeConfiguration<Padre>
{
    public void Configure(EntityTypeBuilder<Padre> builder)
    {
        builder.ToTable("Padres");
        builder.HasKey(p => p.PadreId);
        builder.Property(p => p.Nombre).HasMaxLength(150).IsRequired();
        builder.Property(p => p.Telefono).HasMaxLength(20);
        builder.Property(p => p.Email).HasMaxLength(150);
        builder.Property(p => p.Direccion).HasMaxLength(250);
    }
}
