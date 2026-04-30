using AgenteEntrada.Core.Interfaces;
using AgenteEntrada.Core.Models;
using AgenteEntrada.Core.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

// ── Configuración ──────────────────────────────────────────────────────────
var config = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false)
    .Build();

// ── Inyección de dependencias ──────────────────────────────────────────────
var services = new ServiceCollection();
services.AddSingleton<IConfiguration>(config);
services.AddSingleton<IClienteLLM, ClienteGemini>();
services.AddSingleton<IAgenteEntrada, AgenteEntradaService>();

var sp = services.BuildServiceProvider();
var agente = sp.GetRequiredService<IAgenteEntrada>();

// ── Inicio de sesión ───────────────────────────────────────────────────────
Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine("╔══════════════════════════════════════════════════╗");
Console.WriteLine("║      AGENTE DE ENTRADA — Soporte Técnico N1      ║");
Console.WriteLine("╚══════════════════════════════════════════════════╝");
Console.ResetColor();
Console.WriteLine();

var sesion = new Sesion { UsuarioId = "usuario-test" };

Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("[AGENTE] Hola! Soy el agente de soporte técnico. ¿En qué te puedo ayudar hoy?");
Console.ResetColor();
Console.WriteLine();

// ── Loop de conversación ───────────────────────────────────────────────────
while (true)
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.Write("[VOS] ");
    Console.ResetColor();

    var input = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(input)) continue;
    if (input.ToLower() is "salir" or "exit" or "quit") break;

    Console.WriteLine();

    try
    {
        var respuesta = await agente.ProcesarMensajeAsync(sesion, input);

        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write("[AGENTE] ");
        Console.ResetColor();
        Console.WriteLine(respuesta);
        Console.WriteLine();

        // Verificar si el agente ya tiene toda la info
        if (agente.EstaListaParaDerivar(sesion))
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("══════════════════════════════════════════════════");
            Console.WriteLine("  ✓ AGENTE LISTO PARA DERIVAR AL ENRUTADOR");
            Console.WriteLine();
            Console.WriteLine($"  Descripción : {sesion.DescripcionProblema}");
            Console.WriteLine($"  Sistema     : {sesion.SistemaAfectado}");
            Console.WriteLine($"  Tipo error  : {sesion.TipoError}");
            Console.WriteLine("══════════════════════════════════════════════════");
            Console.ResetColor();
            Console.WriteLine();
            Console.WriteLine("  [Acá iría la llamada a la API del Agente Enrutador]");
            Console.WriteLine();
            break;
        }
    }
    catch (Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"[ERROR] {ex.Message}");
        Console.ResetColor();
        Console.WriteLine();
    }
}

Console.WriteLine("Sesión finalizada.");
