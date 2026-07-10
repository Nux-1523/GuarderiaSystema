using GuarderiaManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GuarderiaManagement.Infrastructure.Persistence.Configurations;

public class ActividadConfiguration : IEntityTypeConfiguration<Actividad>
{
    public void Configure(EntityTypeBuilder<Actividad> builder)
    {
        builder.ToTable("Actividades");
        builder.HasKey(a => a.ActividadId);
        builder.Property(a => a.Nombre).HasMaxLength(150).IsRequired();
        builder.Property(a => a.Descripcion).HasMaxLength(300);
        builder.Property(a => a.Grupo).HasMaxLength(50);

        builder.HasOne(a => a.Cuidador)
            .WithMany(c => c.Actividades)
            .HasForeignKey(a => a.CuidadorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
