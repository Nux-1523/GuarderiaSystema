using GuarderiaManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GuarderiaManagement.Infrastructure.Persistence.Configurations;

public class CuidadorConfiguration : IEntityTypeConfiguration<Cuidador>
{
    public void Configure(EntityTypeBuilder<Cuidador> builder)
    {
        builder.ToTable("Cuidadores");
        builder.HasKey(c => c.CuidadorId);
        builder.Property(c => c.Nombre).HasMaxLength(150).IsRequired();
        builder.Property(c => c.Turno).HasMaxLength(50);
        builder.Property(c => c.Telefono).HasMaxLength(20);
        builder.Property(c => c.Especialidad).HasMaxLength(100);
    }
}
