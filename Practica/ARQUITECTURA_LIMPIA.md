# Arquitectura Limpia - Workshop Kidzania

## 📐 Estructura de Proyectos

Ambos días (Day1 y Day2) siguen la **arquitectura limpia** (Clean Architecture) organizada en 4 capas:

### **Día 1 - Reservas de Atracciones**

```
Practica/Day1/
├── Kidzania.Day1.Domain/                  # Dominio (Entidades, Value Objects)
│   ├── Entities/
│   │   ├── Attraction.cs                  # Entidad: Atracción
│   │   └── Booking.cs                     # Entidad: Reserva
│   └── ValueObjects/
│       └── BookingOutcome.cs              # VO: Resultado de operación
│
├── Kidzania.Day1.Application/             # Aplicación (Servicios, Use Cases)
│   └── Services/
│       └── WorkshopOperationsService.cs   # Servicio: Lógica de negocio
│
├── Kidzania.Day1.Infrastructure/          # Infraestructura (Persistencia, etc)
│   └── DependencyInjection.cs             # Registro de servicios
│
├── Kidzania.Day1.Api/                     # Presentación (Endpoints, Contratos)
│   ├── Program.cs                         # Configuración y mapeo de rutas
│   ├── Contracts/
│   │   └── CreateBookingRequest.cs        # DTO: Contrato de entrada
│   └── Security/                          # Seguridad específica de API
│
└── Kidzania.Day1.Api.Tests/               # Pruebas unitarias
    └── UnitTest1.cs
```

### **Día 2 - Gestión de Incidentes Operativos**

```
Practica/Day2/
├── Kidzania.Day2.Domain/                  # Dominio
│   └── Entities/
│       └── Incident.cs                    # Entidad: Incidente (+ enum Severity)
│
├── Kidzania.Day2.Application/             # Aplicación
│   ├── Services/
│   │   └── IncidentService.cs             # Servicio: Gestión de incidentes
│   └── ValueObjects/
│       └── IncidentOutcome.cs             # VO: Resultado de operación
│
├── Kidzania.Day2.Infrastructure/          # Infraestructura
│   └── DependencyInjection.cs
│
├── Kidzania.Day2.Api/                     # Presentación
│   ├── Program.cs                         # Config + Swagger + Auth + RateLimiting
│   ├── Contracts/
│   │   └── CreateIncidentRequest.cs       # DTO: Contrato de entrada
│   └── Security/
│       └── ApiKeyAuthenticationHandler.cs # Autenticación custom
│
└── Kidzania.Day2.Api.Tests/               # Pruebas
    └── UnitTest1.cs
```

---

## 🎯 Responsabilidades por Capa

### 1️⃣ **Domain** (Capa de Negocio)
- **No depende de nada**
- Contiene entidades, enums y value objects
- Define las reglas de negocio puras
- Ejemplo: `Attraction`, `Booking`, `BookingOutcome`

### 2️⃣ **Application** (Capa de Aplicación)
- **Depende de:** Domain
- Contiene servicios y casos de uso
- Implementa la orquestación de lógica
- Contratos internos (DTOs de aplicación)
- Ejemplo: `WorkshopOperationsService`, `CreateBookingRequest`

### 3️⃣ **Infrastructure** (Capa de Infraestructura)
- **Depende de:** Domain
- Servicios de acceso a datos (repositorios, EF Core)
- Servicios externos (logging, caché, mensajería)
- Configuración de DI para infraestructura
- Ejemplo: `DependencyInjection.cs` (placeholder en workshop)

### 4️⃣ **Api** (Capa de Presentación)
- **Depende de:** Application, Infrastructure, Domain
- Controladores / Endpoints
- DTOs específicos de API (Contracts)
- Configuración de Swagger, Auth, etc.
- Mapeo de rutas HTTP
- Ejemplo: `Program.cs`, `CreateIncidentRequest.cs` (DTO de API)

---

## 🔄 Flujo de Dependencias

```
Api (HttpRequest)
  ↓
  ├─→ Program.cs (mapea rutas)
  │
  ├─→ CreateBookingRequest (DTO de entrada)
  │
  ├─→ Application.Services.WorkshopOperationsService
  │   (orquesta lógica)
  │
  ├─→ Domain.Entities (Attraction, Booking)
  │   (reglas de negocio puras)
  │
  └─→ Domain.ValueObjects.BookingOutcome
      (encapsula resultado)
```

---

## 📋 Flujo Típico: Crear Reserva (Day1)

```csharp
// 1. Request llega por HTTP a /api/bookings POST
api.MapPost("/bookings", (CreateBookingRequest request, WorkshopOperationsService service) =>
{
    // 2. Service orquesta la lógica
    var outcome = service.CreateBooking(request);
    
    // 3. Service valida reglas del dominio
    // - Atracción existe
    // - Edad mínima cumplida
    // - Cupo disponible
    
    // 4. Domain crea entidad Booking
    var booking = new Booking(Guid.NewGuid(), ...);
    
    // 5. Outcome encapsula el resultado
    return BookingOutcome.Ok(booking);
    
    // 6. Api retorna 201 Created o error
    return outcome.Success 
        ? Results.Created($"/api/bookings/{outcome.Booking!.Id}", outcome.Booking)
        : Results.Problem(outcome.Error, statusCode: outcome.StatusCode);
});
```

---

## ✅ Ventajas de esta Estructura

| Beneficio | Razón |
|-----------|--------|
| **Testeable** | Capas desacopladas → fácil mockar |
| **Mantenible** | Responsabilidades claras |
| **Escalable** | Agregar Infrastructure sin tocar Api |
| **Flexible** | Cambiar persistencia sin tocar Domain |
| **Reusable** | Application/Domain independientes del framework |

---

## 🧪 Testing con Arquitectura Limpia

```csharp
// ✅ Test de Application (sin HTTP, sin BD)
[Fact]
public void CreateBooking_ReturnsCreated_WhenRequestIsValid()
{
    // Arrange
    var service = new WorkshopOperationsService(); // ← Lógica pura
    var attraction = service.GetAttractions().First();
    var request = new CreateBookingRequest(...);
    
    // Act
    var result = service.CreateBooking(request);
    
    // Assert
    Assert.True(result.Success);
}

// ❌ NO: test de API (requiere HTTP, BD mock, etc)
// Por eso tests en Application, no en Api
```

---

## 🚀 Evolución Futura

Cuando agrega **persistencia real**:

```csharp
// Infrastructure/Repositories/BookingRepository.cs
public class BookingRepository : IBookingRepository
{
    private readonly AppDbContext _db;
    
    public async Task<Booking> AddAsync(Booking booking)
    {
        _db.Bookings.Add(booking);
        await _db.SaveChangesAsync();
        return booking;
    }
}

// Inyectar en Program.cs sin tocar ni Domain ni Application
builder.Services.AddScoped<IBookingRepository, BookingRepository>();
```

---

## 📦 Dependencias Permitidas

```
✅ Api → Application → Domain
✅ Api → Infrastructure → Domain
✅ Application → Domain
✅ Infrastructure → Domain

❌ Domain → Application
❌ Domain → Infrastructure
❌ Domain → Api
```

La **regla de oro:** Domain nunca depende de nada más arriba.

---

## 🎓 Para el Workshop

1. **Entiende el flujo:** Sigue una request desde `/api/bookings` hasta `Domain.Entities.Booking`
2. **Expande con Copilot:** Pide agregar nuevas validaciones en `Application.Services`
3. **Respeta las capas:** Nunca metas lógica de API en Domain
4. **Prueba cada capa:** Tests de Application sin HTTP

---

**Autor:** Workshop Kidzania
**Versión:** 1.0
**Última actualización:** 2026-07-15
