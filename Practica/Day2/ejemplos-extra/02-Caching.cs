// TEMA EXTRA 2: CACHING CON IMEMORYCACHE
// Duración: 5 minutos
// Modelo Copilot recomendado: Balanceado (GPT-4 Turbo)

using Microsoft.Extensions.Caching.Memory;

// ============================================
// PASO 1: Registrar IMemoryCache en Program.cs
// ============================================

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMemoryCache(); // ← Agregar esta línea
builder.Services.AddScoped<IIncidentService, IncidentService>();
builder.Services.AddControllers();

var app = builder.Build();
app.MapControllers();
app.Run();

// ============================================
// PASO 2: Inyectar IMemoryCache en el Service
// ============================================

public interface IIncidentService
{
    Task<Incident> GetIncidentAsync(string id);
    Task<Incident> CreateIncidentAsync(CreateIncidentRequest request);
    Task UpdateIncidentAsync(string id, UpdateIncidentRequest request);
}

public class IncidentService : IIncidentService
{
    private readonly IIncidentDbContext _context;
    private readonly IMemoryCache _cache;
    private readonly ILogger<IncidentService> _logger;
    private const int CACHE_EXPIRATION_MINUTES = 5;
    
    public IncidentService(IIncidentDbContext context, IMemoryCache cache, ILogger<IncidentService> logger)
    {
        _context = context;
        _cache = cache;
        _logger = logger;
    }
    
    // ============================================
    // PATRÓN: Cache-Aside (Read-Through)
    // ============================================
    
    public async Task<Incident> GetIncidentAsync(string id)
    {
        // Clave consistente
        string cacheKey = $"incident_{id}";
        
        // Intenta obtener del cache
        if (_cache.TryGetValue(cacheKey, out Incident cachedIncident))
        {
            _logger.LogInformation("Cache HIT para IncidentId: {IncidentId}", id);
            return cachedIncident;
        }
        
        // No está en cache → consulta DB
        _logger.LogInformation("Cache MISS para IncidentId: {IncidentId}. Consultando DB...", id);
        
        var incident = await _context.Incidents
            .FirstOrDefaultAsync(i => i.Id == id);
        
        if (incident != null)
        {
            // Guardar en cache con expiración sliding
            var cacheOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromMinutes(CACHE_EXPIRATION_MINUTES));
            
            _cache.Set(cacheKey, incident, cacheOptions);
            
            _logger.LogInformation("Incident cacheado. Clave: {CacheKey}, Expiración: {Minutes} minutos", 
                cacheKey, CACHE_EXPIRATION_MINUTES);
        }
        
        return incident;
    }
    
    public async Task<Incident> CreateIncidentAsync(CreateIncidentRequest request)
    {
        var incident = new Incident
        {
            Id = request.Id,
            Age = request.Age,
            Description = request.Description,
            CreatedAt = DateTime.UtcNow
        };
        
        _context.Incidents.Add(incident);
        await _context.SaveChangesAsync();
        
        // Guardar en cache inmediatamente
        string cacheKey = $"incident_{incident.Id}";
        var cacheOptions = new MemoryCacheEntryOptions()
            .SetSlidingExpiration(TimeSpan.FromMinutes(CACHE_EXPIRATION_MINUTES));
        
        _cache.Set(cacheKey, incident, cacheOptions);
        
        _logger.LogInformation("Incident creado y cacheado. IncidentId: {IncidentId}", incident.Id);
        
        return incident;
    }
    
    // ============================================
    // INVALIDACIÓN DE CACHE (Event-Based)
    // ============================================
    
    public async Task UpdateIncidentAsync(string id, UpdateIncidentRequest request)
    {
        var incident = await _context.Incidents
            .FirstOrDefaultAsync(i => i.Id == id);
        
        if (incident == null)
            throw new KeyNotFoundException($"Incident {id} not found");
        
        // Actualizar
        incident.Description = request.Description;
        await _context.SaveChangesAsync();
        
        // ❌ INVALIDAR CACHE (quitar entrada antigua)
        string cacheKey = $"incident_{id}";
        _cache.Remove(cacheKey);
        
        _logger.LogInformation("Incident actualizado. Cache invalidado para: {IncidentId}", id);
        
        return incident;
    }
    
    // ============================================
    // BONUS: Invalidación de lista en cache
    // ============================================
    
    public void InvalidateAllIncidentsCache()
    {
        // Si tienes lista cacheada, invalidarla también
        _cache.Remove("incidents_list");
        
        _logger.LogInformation("Cache invalidado: lista completa de incidents");
    }
}

// ============================================
// PASO 3: Usar en IncidentEndpoints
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
        // Cache funciona dentro del service
        var incident = await _service.GetIncidentAsync(id);
        
        if (incident == null)
            return NotFound();
        
        return Ok(incident);
    }
    
    [HttpPost]
    public async Task<IActionResult> CreateIncident([FromBody] CreateIncidentRequest request)
    {
        var incident = await _service.CreateIncidentAsync(request);
        return CreatedAtAction(nameof(GetIncident), new { id = incident.Id }, incident);
    }
    
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateIncident(string id, [FromBody] UpdateIncidentRequest request)
    {
        await _service.UpdateIncidentAsync(id, request);
        return NoContent();
    }
}

// ============================================
// PASO 4: Testing - Prompt para Copilot
// ============================================

/*
PROMPT:
Escribe tests unitarios para validar que el caching funciona:

1. Test de Cache HIT: GetIncident dos veces, debe usar cache (IMemoryCache se llama una sola vez)
2. Test de Cache MISS: GetIncident primera vez, consulta DB (cache vacío)
3. Test de invalidación: CreateIncident, luego UpdateIncident invalida cache
4. Test de expiración: GetIncident, espera 5 minutos, cache expira

Usa Moq para mockear IIncidentDbContext e IMemoryCache.
Verifica cantidad de llamadas a DB (primera = 1, segunda debe ser 0 si cache hit).
*/

// ============================================
// CÓMO PROBAR EN EL TALLER (PASO A PASO)
// ============================================

/*
1. Copiar IncidentService con cache (de arriba)
2. Pegar en Kidzania.Day2.Api/Services/IncidentService.cs
3. Actualizar Program.cs con builder.Services.AddMemoryCache();
4. Copiar tests del prompt de Copilot
5. Correr: dotnet test

Puntos de control:
✅ Primer GET: Log "Cache MISS" → consulta DB
✅ Segundo GET (al instante): Log "Cache HIT" → no consulta DB
✅ PUT (update): Log "Cache invalidado"
✅ GET post-update: Log "Cache MISS" nuevamente (porque se invalidó)
✅ Latencia: Primera llamada ~200ms, segunda ~1ms (200x mejora)

MEDICIÓN EN VIVO:
- Abrir Fiddler o Chrome DevTools (Network tab)
- POST /incidents → crear uno
- GET /incidents/123 → ~200ms (DB hit)
- GET /incidents/123 → ~1ms (cache hit)
- Mostrar la diferencia a la audiencia
*/
