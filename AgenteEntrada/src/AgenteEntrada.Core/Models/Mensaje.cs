namespace AgenteEntrada.Core.Models;

public class Mensaje
{
    public string Rol { get; set; } = string.Empty;   // "usuario" o "agente"
    public string Contenido { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.Now;
}
