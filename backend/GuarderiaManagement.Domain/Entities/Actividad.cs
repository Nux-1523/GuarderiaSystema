namespace GuarderiaManagement.Domain.Entities;

public class Actividad
{
    public int ActividadId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public string Grupo { get; set; } = string.Empty;

    // Clave foránea hacia Cuidador (quién dirige la actividad)
    public int CuidadorId { get; set; }
    public Cuidador? Cuidador { get; set; }
}
