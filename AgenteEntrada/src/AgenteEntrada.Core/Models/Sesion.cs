namespace AgenteEntrada.Core.Models;

public enum EstadoSesion
{
    Iniciada,
    RecolectandoDatos,
    ListaParaDerivar,
    Derivada
}

public class Sesion
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string UsuarioId { get; set; } = string.Empty;
    public EstadoSesion Estado { get; set; } = EstadoSesion.Iniciada;
    public List<Mensaje> Historial { get; set; } = new();
    public DateTime Inicio { get; set; } = DateTime.Now;

    // Datos recolectados del incidente
    public string? DescripcionProblema { get; set; }
    public string? SistemaAfectado { get; set; }
    public string? TipoError { get; set; }

    public bool TieneSuficienteInformacion =>
        !string.IsNullOrEmpty(DescripcionProblema) &&
        !string.IsNullOrEmpty(SistemaAfectado) &&
        !string.IsNullOrEmpty(TipoError);
}
