using AgenteEntrada.Core.Interfaces;
using AgenteEntrada.Core.Models;

namespace AgenteEntrada.Core.Services;

/// <summary>
/// Agente de Entrada: habla con el usuario, recolecta datos del incidente
/// y decide cuándo tiene suficiente información para derivar al Agente Enrutador.
/// </summary>
public class AgenteEntradaService : IAgenteEntrada
{
    private readonly IClienteLLM _llm;

    // Prompt de sistema: define el rol y comportamiento del agente
    private const string PROMPT_SISTEMA = """
        Sos el Agente de Entrada de un sistema de soporte técnico de nivel 1 para un e-commerce.
        Tu trabajo es hablar con el usuario que reporta un problema, recolectar la información
        necesaria para que el sistema pueda resolver el incidente, e informar el estado del proceso.

        Para poder derivar el incidente al siguiente agente necesitás obtener obligatoriamente:
        1. DESCRIPCION_PROBLEMA: una descripción clara de qué está fallando
        2. SISTEMA_AFECTADO: qué parte del sistema tiene el problema (stock, precios, ordenes, usuarios, carrito)
        3. TIPO_ERROR: qué tipo de error es (dato incorrecto, operacion bloqueada, inconsistencia, error de sistema)

        Reglas que tenés que seguir:
        - Hablá siempre en español rioplatense, de forma amigable y clara.
        - Si el usuario no dio toda la información, preguntá puntualmente qué falta. Una pregunta a la vez.
        - Cuando tengas los tres datos, respondé EXACTAMENTE con este formato JSON al final de tu respuesta:
          [DATOS_COMPLETOS]{"descripcion":"...","sistema":"...","tipo":"..."}[/DATOS_COMPLETOS]
        - Si el usuario pregunta algo que no tiene que ver con el sistema, redirigilo amablemente.
        - No inventes información. Solo trabajá con lo que te dice el usuario.
        - Nunca digas que sos un modelo de IA. Sos el Agente de Soporte Técnico.
        """;

    public AgenteEntradaService(IClienteLLM llm)
    {
        _llm = llm;
    }

    public async Task<string> ProcesarMensajeAsync(Sesion sesion, string mensajeUsuario)
    {
        // Agregar mensaje del usuario al historial
        sesion.Historial.Add(new Mensaje
        {
            Rol = "usuario",
            Contenido = mensajeUsuario
        });

        // Construir historial para el LLM (sin el mensaje actual)
        var historialLLM = sesion.Historial
            .Take(sesion.Historial.Count - 1)
            .Select(m => (m.Rol, m.Contenido))
            .ToList();

        // Llamar al LLM
        var respuesta = await _llm.EnviarMensajeAsync(PROMPT_SISTEMA, historialLLM, mensajeUsuario);

        // Intentar extraer datos completos si el agente los incluyó
        var datosExtraidos = ExtraerDatosCompletos(respuesta);
        if (datosExtraidos != null)
        {
            sesion.DescripcionProblema = datosExtraidos.Value.descripcion;
            sesion.SistemaAfectado     = datosExtraidos.Value.sistema;
            sesion.TipoError           = datosExtraidos.Value.tipo;
            sesion.Estado              = EstadoSesion.ListaParaDerivar;
        }

        // Limpiar el JSON técnico de la respuesta antes de mostrarla al usuario
        var respuestaLimpia = LimpiarRespuesta(respuesta);

        // Agregar respuesta del agente al historial
        sesion.Historial.Add(new Mensaje
        {
            Rol = "agente",
            Contenido = respuestaLimpia
        });

        return respuestaLimpia;
    }

    public bool EstaListaParaDerivar(Sesion sesion)
        => sesion.Estado == EstadoSesion.ListaParaDerivar;

    // ── Helpers privados ────────────────────────────────────────────────────

    private (string descripcion, string sistema, string tipo)? ExtraerDatosCompletos(string respuesta)
    {
        const string INICIO = "[DATOS_COMPLETOS]";
        const string FIN    = "[/DATOS_COMPLETOS]";

        var idxInicio = respuesta.IndexOf(INICIO);
        var idxFin    = respuesta.IndexOf(FIN);

        if (idxInicio == -1 || idxFin == -1) return null;

        var json = respuesta[(idxInicio + INICIO.Length)..idxFin].Trim();

        try
        {
            var doc = System.Text.Json.JsonDocument.Parse(json);
            var root = doc.RootElement;
            return (
                root.GetProperty("descripcion").GetString() ?? "",
                root.GetProperty("sistema").GetString() ?? "",
                root.GetProperty("tipo").GetString() ?? ""
            );
        }
        catch
        {
            return null;
        }
    }

    private string LimpiarRespuesta(string respuesta)
    {
        const string INICIO = "[DATOS_COMPLETOS]";
        const string FIN    = "[/DATOS_COMPLETOS]";

        var idxInicio = respuesta.IndexOf(INICIO);
        if (idxInicio == -1) return respuesta;

        var idxFin = respuesta.IndexOf(FIN);
        if (idxFin == -1) return respuesta;

        return (respuesta[..idxInicio] + respuesta[(idxFin + FIN.Length)..]).Trim();
    }
}
