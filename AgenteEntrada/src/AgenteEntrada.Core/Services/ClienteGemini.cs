using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using AgenteEntrada.Core.Interfaces;
using Microsoft.Extensions.Configuration;

namespace AgenteEntrada.Core.Services;

public class ClienteGemini : IClienteLLM
{
    private readonly string _apiKey;
    private readonly string _modelo;
    private readonly HttpClient _http;

    public ClienteGemini(IConfiguration config)
    {
        _apiKey = config["Gemini:ApiKey"] ?? throw new ArgumentException("Gemini:ApiKey no configurado");
        _modelo = config["Gemini:Modelo"] ?? "gemini-1.5-flash";
        _http = new HttpClient();
    }

    public async Task<string> EnviarMensajeAsync(
        string promptSistema,
        List<(string rol, string contenido)> historial,
        string mensajeUsuario)
    {
        var url = $"https://generativelanguage.googleapis.com/v1beta/models/{_modelo}:generateContent?key={_apiKey}";

        var contents = new List<object>();

        foreach (var (rol, contenido) in historial)
        {
            var geminiRol = rol == "usuario" ? "user" : "model";
            contents.Add(new
            {
                role = geminiRol,
                parts = new[] { new { text = contenido } }
            });
        }

        contents.Add(new
        {
            role = "user",
            parts = new[] { new { text = mensajeUsuario } }
        });

        var body = new
        {
            system_instruction = new
            {
                parts = new[] { new { text = promptSistema } }
            },
            contents
        };

        var json = JsonSerializer.Serialize(body);
        var response = await _http.PostAsync(url, new StringContent(json, Encoding.UTF8, "application/json"));

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new HttpRequestException($"Error {(int)response.StatusCode}: {error}");
        }

        var result = await response.Content.ReadFromJsonAsync<JsonElement>();
        return result
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString() ?? string.Empty;
    }
}
