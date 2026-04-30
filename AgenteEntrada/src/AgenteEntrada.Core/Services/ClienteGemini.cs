using AgenteEntrada.Core.Interfaces;
using Google.Cloud.AIPlatform.V1;
using Google.Protobuf.Collections;
using Microsoft.Extensions.Configuration;

namespace AgenteEntrada.Core.Services;

/// <summary>
/// Cliente que se conecta a Gemini via Vertex AI.
/// </summary>
public class ClienteGemini : IClienteLLM
{
    private readonly string _projectId;
    private readonly string _location;
    private readonly string _modelo;
    private readonly PredictionServiceClient _client;

    public ClienteGemini(IConfiguration config)
    {
        _projectId = config["Gemini:ProjectId"] ?? throw new ArgumentException("Gemini:ProjectId no configurado");
        _location   = config["Gemini:Location"] ?? "us-central1";
        _modelo     = config["Gemini:Modelo"]   ?? "gemini-1.5-flash";

        _client = new PredictionServiceClientBuilder
        {
            Endpoint = $"{_location}-aiplatform.googleapis.com"
        }.Build();
    }

    public async Task<string> EnviarMensajeAsync(
        string promptSistema,
        List<(string rol, string contenido)> historial,
        string mensajeUsuario)
    {
        var endpointName = $"projects/{_projectId}/locations/{_location}/publishers/google/models/{_modelo}";

        // Construir contenidos del historial
        var contenidos = new RepeatedField<Content>();

        // Agregar historial previo
        foreach (var (rol, contenido) in historial)
        {
            var geminiRol = rol == "usuario" ? "user" : "model";
            contenidos.Add(new Content
            {
                Role = geminiRol,
                Parts = { new Part { Text = contenido } }
            });
        }

        // Agregar mensaje actual del usuario
        contenidos.Add(new Content
        {
            Role = "user",
            Parts = { new Part { Text = mensajeUsuario } }
        });

        var request = new GenerateContentRequest
        {
            Model = endpointName,
            SystemInstruction = new Content
            {
                Parts = { new Part { Text = promptSistema } }
            },
            Contents = { contenidos }
        };

        var response = await _client.GenerateContentAsync(request);
        return response.Candidates[0].Content.Parts[0].Text;
    }
}
