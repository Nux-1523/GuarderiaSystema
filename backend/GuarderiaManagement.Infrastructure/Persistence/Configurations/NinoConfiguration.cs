using GuarderiaManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GuarderiaManagement.Infrastructure.Persistence.Configurations;

public class NinoConfiguration : IEntityTypeConfiguration<Nino>
{
    public void Configure(EntityTypeBuilder<Nino> builder)
    {
        builder.ToTable("Ninos");
        builder.HasKey(n => n.NinoId);
        builder.Property(n => n.Nombre).HasMaxLength(150).IsRequired();
        builder.Property(n => n.Alergias).HasMaxLength(250);
        builder.Property(n => n.Grupo).HasMaxLength(50);

        builder.HasOne(n => n.Padre)
            .WithMany(p => p.Ninos)
            .HasForeignKey(n => n.PadreId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
