namespace GuarderiaManagement.Application.Padres.DTOs;

public class PadreDto
{
    public int PadreId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Direccion { get; set; } = string.Empty;
}
