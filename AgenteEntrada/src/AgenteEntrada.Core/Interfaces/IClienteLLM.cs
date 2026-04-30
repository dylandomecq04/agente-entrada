namespace AgenteEntrada.Core.Interfaces;

public interface IClienteLLM
{
    Task<string> EnviarMensajeAsync(string promptSistema, List<(string rol, string contenido)> historial, string mensajeUsuario);
}
