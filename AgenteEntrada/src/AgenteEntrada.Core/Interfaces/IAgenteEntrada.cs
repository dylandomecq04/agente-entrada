using AgenteEntrada.Core.Models;

namespace AgenteEntrada.Core.Interfaces;

public interface IAgenteEntrada
{
    Task<string> ProcesarMensajeAsync(Sesion sesion, string mensajeUsuario);
    bool EstaListaParaDerivar(Sesion sesion);
}
