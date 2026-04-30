# Agente de Entrada — Setup

## Estructura del proyecto

```
AgenteEntrada/
├── AgenteEntrada.sln
└── src/
    ├── AgenteEntrada.Core/          ← Lógica del agente (modelos, servicios, interfaces)
    │   ├── Interfaces/
    │   │   ├── IAgenteEntrada.cs
    │   │   └── IClienteLLM.cs
    │   ├── Models/
    │   │   ├── Mensaje.cs
    │   │   └── Sesion.cs
    │   └── Services/
    │       ├── AgenteEntradaService.cs   ← El cerebro del agente
    │       └── ClienteGemini.cs          ← Conexión con Gemini
    └── AgenteEntrada.Console/       ← App de consola para probar
        ├── Program.cs
        └── appsettings.json
```

## Paso 1 — Crear cuenta en Google Cloud y obtener credenciales

1. Ir a https://console.cloud.google.com
2. Crear un proyecto nuevo (o usar uno existente)
3. Habilitar la API **Vertex AI**:
   - En el buscador escribir "Vertex AI API"
   - Hacer clic en "Habilitar"
4. Copiar el **Project ID** (está en el dashboard principal, arriba a la izquierda)

## Paso 2 — Instalar Google Cloud CLI

1. Descargar desde https://cloud.google.com/sdk/docs/install
2. Instalarlo y correr en la terminal:
```bash
gcloud auth application-default login
```
3. Seguir los pasos en el navegador para autenticarte

> Esto crea credenciales locales que el SDK de .NET usa automáticamente.
> No necesitás poner ninguna API key en el código.

## Paso 3 — Configurar appsettings.json

Abrir `src/AgenteEntrada.Console/appsettings.json` y reemplazar:

```json
{
  "Gemini": {
    "ProjectId": "TU_PROJECT_ID_DE_GOOGLE_CLOUD",
    "Location": "us-central1",
    "Modelo": "gemini-1.5-flash"
  }
}
```

Reemplazar `TU_PROJECT_ID_DE_GOOGLE_CLOUD` con el ID de tu proyecto de Google Cloud.

## Paso 4 — Restaurar dependencias y compilar

```bash
cd AgenteEntrada
dotnet restore
dotnet build
```

## Paso 5 — Correr el agente

```bash
cd src/AgenteEntrada.Console
dotnet run
```

## Ejemplo de conversación esperada

```
[AGENTE] Hola! Soy el agente de soporte técnico. ¿En qué te puedo ayudar hoy?

[VOS] Tengo un problema con el stock

[AGENTE] Entendido. ¿Podés contarme un poco más qué está pasando exactamente con el stock?

[VOS] Un producto figura con stock disponible pero cuando lo agrego al carrito me da error

[AGENTE] Gracias. Y cuando dice "error", ¿te aparece algún mensaje en particular?

[VOS] Dice que no hay stock disponible pero en el panel figura que hay 10 unidades

[AGENTE] Perfecto, ya tengo toda la información que necesito.
         Voy a derivar tu caso al equipo correspondiente ahora mismo.

══════════════════════════════════════════════════
  ✓ AGENTE LISTO PARA DERIVAR AL ENRUTADOR

  Descripción : Stock figura disponible pero al agregar al carrito da error de sin stock
  Sistema     : stock
  Tipo error  : inconsistencia
══════════════════════════════════════════════════
```

## Cómo funciona por dentro

1. `Program.cs` — arranca la app, configura DI y corre el loop de conversación
2. `AgenteEntradaService` — lógica principal del agente:
   - Mantiene el historial de la conversación
   - Le pasa el prompt de sistema + historial + mensaje al LLM
   - Detecta cuando el LLM incluyó los datos completos en la respuesta
   - Actualiza el estado de la sesión
3. `ClienteGemini` — habla con la API de Gemini vía Vertex AI
4. `Sesion` — guarda el estado de la conversación (historial, datos recolectados, estado)

## Próximos pasos (cuando esté funcionando esto)

- [ ] Reemplazar el loop de consola por un endpoint HTTP que reciba mensajes de Teams
- [ ] Persistir la sesión en la base de datos (tabla conversations + messages)
- [ ] Implementar la llamada real a la API del Agente Enrutador cuando se detecte que hay suficiente información
- [ ] Agregar manejo de sesiones expiradas
