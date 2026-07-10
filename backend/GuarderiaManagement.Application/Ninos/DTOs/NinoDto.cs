namespace GuarderiaManagement.Application.Ninos.DTOs;

public class NinoDto
{
    public int NinoId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int Edad { get; set; }
    public string Alergias { get; set; } = string.Empty;
    public string Grupo { get; set; } = string.Empty;
    public int PadreId { get; set; }
}
