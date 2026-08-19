// TEMA EXTRA 1: LOGGING ESTRUCTURADO
// Archivos: IncidentEndpoints.cs, Program.cs
// Duración: 5 minutos
// Modelo Copilot recomendado: Balanceado (GPT-4 Turbo)

// ============================================
// PASO 1: Configurar Serilog en Program.cs
// ============================================

// Antes: Program.cs sin logging estructurado
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();

// Después: Program.cs CON Serilog
using Serilog;
using Serilog.Sinks.MSSqlServer;

var builder = WebApplication.CreateBuilder(args);

// Configurar Serilog
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .WriteTo.Console(outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss}] [{Level}] {Message:lj}{NewLine}{Exception}")
    .WriteTo.File("logs/incidents-.txt", rollingInterval: RollingInterval.Day)
    .Enrich.FromLogContext()
    .Enrich.WithProperty("Application", "Kidzania.Day2.Api")
    .CreateLogger();

builder.Logging.ClearProviders();
builder.Logging.AddSerilog();

builder.Services.AddControllers();

var app = builder.Build();
app.MapControllers();
app.Run();

// ============================================
// PASO 2: Agregar logging estructurado en IncidentEndpoints.cs
// ============================================

using Serilog;
using Serilog.Context;

[ApiController]
[Route("[controller]")]
public class IncidentEndpoints : ControllerBase
{
    private readonly IIncidentService _service;
    private readonly ILogger<IncidentEndpoints> _logger;
    
    public IncidentEndpoints(IIncidentService service, ILogger<IncidentEndpoints> logger)
    {
        _service = service;
        _logger = logger;
    }
    
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> CreateIncident([FromBody] CreateIncidentRequest request)
    {
        var correlationId = HttpContext.TraceIdentifier;
        using (LogContext.PushProperty("CorrelationId", correlationId))
        {
            var startTime = DateTime.UtcNow;
            
            try
            {
                // Log inicio
                _logger.LogInformation("CreateIncident started {@Request}", new
                {
                    IncidentId = request.Id,
                    Age = request.Age,
                    Timestamp = DateTime.UtcNow,
                    Source = "CreateIncident"
                });
                
                // Validar edad
                if (request.Age <= 18)
                {
                    _logger.LogWarning("CreateIncident validation failed: Age too low. {@ValidationError}", new
                    {
                        ProvidedAge = request.Age,
                        MinimumAge = 18,
                        IncidentId = request.Id,
                        Severity = "VALIDATION_FAILED"
                    });
                    
                    return BadRequest(new { error = "Age must be greater than 18" });
                }
                
                // Verificar duplicado
                var existing = await _service.GetIncidentAsync(request.Id);
                if (existing != null)
                {
                    _logger.LogWarning("CreateIncident duplicate ID detected. {@DuplicateError}", new
                    {
                        IncidentId = request.Id,
                        ExistingCreatedAt = existing.CreatedAt
                    });
                    
                    return Conflict(new { error = "Incident with this ID already exists" });
                }
                
                // Crear
                var incident = await _service.CreateIncidentAsync(request);
                
                var durationMs = (DateTime.UtcNow - startTime).TotalMilliseconds;
                
                // Log éxito
                _logger.LogInformation("CreateIncident completed successfully. {@IncidentCreated}", new
                {
                    IncidentId = incident.Id,
                    CreatedAt = incident.CreatedAt,
                    DurationMs = Math.Round(durationMs, 2),
                    Status = 201
                });
                
                return CreatedAtAction(nameof(GetIncident), new { id = incident.Id }, incident);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CreateIncident failed with exception. {@ErrorContext}", new
                {
                    IncidentId = request.Id,
                    ErrorMessage = ex.Message,
                    ErrorType = ex.GetType().Name,
                    StackTrace = ex.StackTrace
                });
                
                throw;
            }
        }
    }
    
    [HttpGet("{id}")]
    public async Task<IActionResult> GetIncident(string id)
    {
        _logger.LogDebug("GetIncident called with ID: {IncidentId}", id);
        
        var incident = await _service.GetIncidentAsync(id);
        if (incident == null)
        {
            _logger.LogWarning("GetIncident not found: {IncidentId}", id);
            return NotFound();
        }
        
        return Ok(incident);
    }
}

// ============================================
// PASO 3: Visualizar los logs
// ============================================

// Los logs se guardan en: logs/incidents-YYYY-MM-DD.txt
// Contenido esperado:
/*
[2026-07-15 14:30:00] [Information] CreateIncident started {"IncidentId":"inc-001","Age":25,"Timestamp":"2026-07-15T14:30:00.1234567Z","Source":"CreateIncident","CorrelationId":"0HN1GJ0G1234..."}
[2026-07-15 14:30:00] [Warning] CreateIncident validation failed: Age too low. {"ProvidedAge":17,"MinimumAge":18,"IncidentId":"inc-001","Severity":"VALIDATION_FAILED","CorrelationId":"0HN1GJ0G1234..."}
[2026-07-15 14:30:01] [Information] CreateIncident completed successfully. {"IncidentId":"inc-001","CreatedAt":"2026-07-15T14:30:01Z","DurationMs":45.23,"Status":201,"CorrelationId":"0HN1GJ0G1234..."}
*/

// ============================================
// PASO 4: Prompt para Copilot (copia y pega)
// ============================================

/*
PROMPT:
Agrega logging estructurado con Serilog al método CreateIncident.

Loguea TODOS estos eventos:
1. Inicio: IncidentId, Age, Timestamp
2. Validación fallida: ProvidedAge, MinimumAge, Severity
3. Duplicate ID: ExistingCreatedAt
4. Éxito: CreatedAt, DurationMs, Status
5. Error: ErrorMessage, ErrorType, StackTrace

Formato: Structured logging con propiedades JSON.
Level: Information (normal), Warning (validación), Error (excepciones).

Incluye CorrelationId en todas las líneas para trazabilidad.
*/

// ============================================
// CÓMO PROBAR EN EL TALLER
// ============================================

/*
1. Copiar el código de arriba (CreateIncident con logging)
2. Pegar en Kidzania.Day2.Api/Controllers/IncidentEndpoints.cs
3. Correr: dotnet build
4. Ejecutar: dotnet run
5. Hacer POST a /incidents con datos válidos e inválidos
6. Ver logs en la carpeta logs/ (archivo .txt con rol diario)
7. Verificar que cada evento está correctamente loguado

Puntos de control:
✅ POST válido → Log Information con status 201
✅ POST age < 18 → Log Warning con validación fallida
✅ POST duplicado → Log Warning con duplicate
✅ POST exception → Log Error con stack trace
✅ Todos logs tienen CorrelationId
*/
