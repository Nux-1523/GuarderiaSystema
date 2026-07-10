namespace GuarderiaManagement.Application.Common.Exceptions;

public class NotFoundException : Exception
{
    public NotFoundException(string entidad, object key)
        : base($"{entidad} con id '{key}' no fue encontrado.") { }
}
