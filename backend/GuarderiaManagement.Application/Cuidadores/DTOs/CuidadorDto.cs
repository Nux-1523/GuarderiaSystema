namespace GuarderiaManagement.Application.Cuidadores.DTOs;

public class CuidadorDto
{
    public int CuidadorId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Turno { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string Especialidad { get; set; } = string.Empty;
}
