// TEMA EXTRA 3: GLOBAL EXCEPTION HANDLER MIDDLEWARE
// Duración: 5 minutos
// Modelo Copilot recomendado: Balanceado (GPT-4 Turbo)

using System.Net;
using System.Text.Json;

// ============================================
// PASO 1: Crear la clase del middleware
// ============================================

public class GlobalExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;
    
    public GlobalExceptionHandlerMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlerMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }
    
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception occurred");
            await HandleExceptionAsync(context, ex);
        }
    }
    
    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        
        // Mapear exception type a status code
        int statusCode = exception switch
        {
            KeyNotFoundException => (int)HttpStatusCode.NotFound,
            ArgumentException => (int)HttpStatusCode.BadRequest,
            UnauthorizedAccessException => (int)HttpStatusCode.Unauthorized,
            _ => (int)HttpStatusCode.InternalServerError
        };
        
        context.Response.StatusCode = statusCode;
        
        // En producción, NO exponer detalles internos
        var isProduction = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Production";
        
        var response = new
        {
            ErrorCode = GetErrorCode(exception),
            Message = isProduction ? "An error occurred" : exception.Message,
            TraceId = context.TraceIdentifier,
            // En desarrollo, incluir más detalles
            Details = !isProduction ? new
            {
                ExceptionType = exception.GetType().Name,
                StackTrace = exception.StackTrace
            } : null
        };
        
        return context.Response.WriteAsJsonAsync(response);
    }
    
    private static string GetErrorCode(Exception exception) => exception switch
    {
        KeyNotFoundException => "NOT_FOUND",
        ArgumentException => "BAD_REQUEST",
        UnauthorizedAccessException => "UNAUTHORIZED",
        _ => "INTERNAL_ERROR"
    };
}

// ============================================
// PASO 2: Registrar el middleware en Program.cs
// ============================================

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddLogging();

var app = builder.Build();

// ← AGREGAR ESTA LÍNEA (al inicio del pipeline)
app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

app.MapControllers();
app.Run();

// ============================================
// PASO 3: Ejemplo de endpoint que usa el middleware
// ============================================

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
    
    [HttpGet("{id}")]
    public async Task<IActionResult> GetIncident(string id)
    {
        if (string.IsNullOrEmpty(id))
            throw new ArgumentException("ID cannot be empty", nameof(id));
        
        var incident = await _service.GetIncidentAsync(id);
        
        if (incident == null)
            throw new KeyNotFoundException($"Incident {id} not found");
        
        return Ok(incident);
    }
    
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> CreateIncident([FromBody] CreateIncidentRequest request)
    {
        if (request.Age <= 18)
            throw new ArgumentException("Age must be greater than 18", nameof(request.Age));
        
        var incident = await _service.CreateIncidentAsync(request);
        
        return CreatedAtAction(nameof(GetIncident), new { id = incident.Id }, incident);
    }
}

// ============================================
// PASO 4: Testing - Casos de error
// ============================================

/*
CASOS A PROBAR (en Postman o REST Client):

1. NOT FOUND (404):
   GET /incidents/nonexistent
   Response:
   {
     "errorCode": "NOT_FOUND",
     "message": "Incident nonexistent not found",
     "traceId": "0HN1GJ0G1234..."
   }

2. BAD REQUEST (400):
   POST /incidents
   Body: { "id": "123", "age": 17 }
   Response:
   {
     "errorCode": "BAD_REQUEST",
     "message": "Age must be greater than 18",
     "traceId": "..."
   }

3. UNAUTHORIZED (401):
   POST /incidents (sin Authorization header)
   Response:
   {
     "errorCode": "UNAUTHORIZED",
     "message": "An error occurred",
     "traceId": "..."
   }

4. INTERNAL ERROR (500):
   Simular DB down o crash
   Response:
   {
     "errorCode": "INTERNAL_ERROR",
     "message": "An error occurred",
     "traceId": "..."
   }
*/

// ============================================
// PASO 5: Custom Exception para dominio
// ============================================

public class BusinessException : Exception
{
    public string ErrorCode { get; set; }
    public Dictionary<string, object> Context { get; set; }
    
    public BusinessException(string message, string errorCode, Dictionary<string, object> context = null)
        : base(message)
    {
        ErrorCode = errorCode;
        Context = context ?? new();
    }
}

// Uso en el endpoint:
[HttpPost]
public async Task<IActionResult> CreateIncident([FromBody] CreateIncidentRequest request)
{
    if (request.Age <= 18)
        throw new BusinessException(
            "Age validation failed",
            "INVALID_AGE",
            new { ProvidedAge = request.Age, MinimumAge = 18 }
        );
    
    var incident = await _service.CreateIncidentAsync(request);
    return CreatedAtAction(nameof(GetIncident), new { id = incident.Id }, incident);
}

// ============================================
// PASO 6: Actualizar middleware para custom exceptions
// ============================================

private static Task HandleExceptionAsync(HttpContext context, Exception exception)
{
    context.Response.ContentType = "application/json";
    
    int statusCode = (int)HttpStatusCode.InternalServerError;
    string errorCode = "INTERNAL_ERROR";
    string message = "An error occurred";
    
    // Mapear exceptions
    if (exception is BusinessException be)
    {
        statusCode = (int)HttpStatusCode.BadRequest;
        errorCode = be.ErrorCode;
        message = be.Message;
    }
    else if (exception is KeyNotFoundException)
    {
        statusCode = (int)HttpStatusCode.NotFound;
        errorCode = "NOT_FOUND";
        message = exception.Message;
    }
    else if (exception is ArgumentException ae)
    {
        statusCode = (int)HttpStatusCode.BadRequest;
        errorCode = "BAD_REQUEST";
        message = ae.Message;
    }
    
    context.Response.StatusCode = statusCode;
    
    var isProduction = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Production";
    
    var response = new
    {
        ErrorCode = errorCode,
        Message = message,
        TraceId = context.TraceIdentifier,
        Timestamp = DateTime.UtcNow,
        Details = !isProduction ? new
        {
            ExceptionType = exception.GetType().Name,
            StackTrace = exception.StackTrace
        } : null
    };
    
    return context.Response.WriteAsJsonAsync(response);
}

// ============================================
// CÓMO PROBAR EN EL TALLER
// ============================================

/*
1. Copiar GlobalExceptionHandlerMiddleware (de arriba)
2. Crear archivo: Kidzania.Day2.Api/Middleware/GlobalExceptionHandlerMiddleware.cs
3. Actualizar Program.cs agregando app.UseMiddleware<GlobalExceptionHandlerMiddleware>();
4. Copiar BusinessException en Models/
5. Correr: dotnet build
6. Ejecutar: dotnet run
7. En REST Client o Postman, hacer requests de los 4 casos de error

Puntos de control:
✅ GET nonexistent → 404 con ErrorCode "NOT_FOUND"
✅ POST age=17 → 400 con ErrorCode "BAD_REQUEST"
✅ POST sin auth → 401
✅ Nunca ver stack trace en response (protegido)
✅ Todos tienen TraceId para correlación en logs

VENTAJAS:
- Respuestas consistentes
- Error code estandarizado
- Stack trace nunca expuesto (seguridad)
- Trazabilidad con TraceId
*/

// ============================================
// PROMPT PARA COPILOT
// ============================================

/*
PROMPT:
Agrega Global Exception Handler Middleware al proyecto.

Requisitos:
1. Capture TODAS las excepciones no manejadas
2. Mapee a status codes: KeyNotFoundException=404, ArgumentException=400, default=500
3. Response JSON con: ErrorCode, Message, TraceId, Timestamp
4. En producción: NO incluya StackTrace
5. En desarrollo: SÍ incluya StackTrace para debugging
6. Loguee cada exception

Implementa también BusinessException custom para errores de dominio.
*/
