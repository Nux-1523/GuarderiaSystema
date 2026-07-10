namespace GuarderiaManagement.Application.Actividades.DTOs;

public class ActividadDto
{
    public int ActividadId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public string Grupo { get; set; } = string.Empty;
    public int CuidadorId { get; set; }
}
