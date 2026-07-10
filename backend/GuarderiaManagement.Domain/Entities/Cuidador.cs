namespace GuarderiaManagement.Domain.Entities;

public class Cuidador
{
    public int CuidadorId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Turno { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string Especialidad { get; set; } = string.Empty;

    // Un cuidador puede dirigir varias actividades
    public ICollection<Actividad> Actividades { get; set; } = new List<Actividad>();
}
