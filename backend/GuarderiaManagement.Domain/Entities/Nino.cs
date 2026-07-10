namespace GuarderiaManagement.Domain.Entities;

public class Nino
{
    public int NinoId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int Edad { get; set; }
    public string Alergias { get; set; } = string.Empty;
    public string Grupo { get; set; } = string.Empty;

    // Clave foránea hacia Padre
    public int PadreId { get; set; }
    public Padre? Padre { get; set; }
}
