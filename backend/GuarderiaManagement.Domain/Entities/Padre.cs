namespace GuarderiaManagement.Domain.Entities;

public class Padre
{
    public int PadreId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Direccion { get; set; } = string.Empty;

    // Un padre puede tener varios niños a cargo
    public ICollection<Nino> Ninos { get; set; } = new List<Nino>();
}
