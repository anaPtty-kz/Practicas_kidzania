# 🏗️ Prácticas - Workshop Kidzania (Arquitectura Limpia)

> Dos APIs construidas con **arquitectura limpia** para demostrar flujos profesionales de desarrollo con GitHub Copilot

---

## 📂 Estructura

```
Practica/
├── Day1/                                  # Día 1: Reservas de Atracciones
│   ├── Kidzania.Day1.Api/                # Endpoints y presentación
│   ├── Kidzania.Day1.Application/        # Lógica de negocio
│   ├── Kidzania.Day1.Domain/             # Entidades del dominio
│   ├── Kidzania.Day1.Infrastructure/     # Persistencia (preparada)
│   └── Kidzania.Day1.Api.Tests/          # Tests unitarios
│
├── Day2/                                  # Día 2: Gestión de Incidentes  
│   ├── Kidzania.Day2.Api/                # Endpoints + Seguridad
│   ├── Kidzania.Day2.Application/        # Lógica de negocio
│   ├── Kidzania.Day2.Domain/             # Entidades del dominio
│   ├── Kidzania.Day2.Infrastructure/     # Persistencia (preparada)
│   ├── Kidzania.Day2.Api.Tests/          # Tests unitarios
│   ├── loadtests/                        # Tests de carga (k6)
│   ├── mcp/                              # Perfil MCP
│   ├── spec-kits/                        # SpecKit templates
│   └── specs/                            # OpenAPI spec
│
└── ARQUITECTURA_LIMPIA.md               # 📖 Guía de capas
```

---

## 🎯 Proyectos

### **Day 1: Reservas de Atracciones (3 horas)**

Construir una API de reservas con validaciones de edad mínima y cupo.

**Proyectos:**
- `Kidzania.Day1.Api` - 4 endpoints GET/POST
- `Kidzania.Day1.Application` - Servicio `WorkshopOperationsService`
- `Kidzania.Day1.Domain` - Entidades `Attraction`, `Booking`
- `Kidzania.Day1.Infrastructure` - Persistencia (placeholder)
- `Kidzania.Day1.Api.Tests` - 2 tests de lógica

**Flujo de aprendizaje:**
1. Entender ciclo: objetivo → prompt → diff → test
2. Implementar validaciones con Copilot
3. Refactor y code review asistido
4. Testear cada cambio

---

### **Day 2: Gestión de Incidentes (3 horas)**

Construir una API spec-driven con seguridad y stress testing.

**Proyectos:**
- `Kidzania.Day2.Api` - Endpoints + API Key auth + RateLimiting
- `Kidzania.Day2.Application` - Servicio `IncidentService`
- `Kidzania.Day2.Domain` - Entidad `Incident` + enum `IncidentSeverity`
- `Kidzania.Day2.Infrastructure` - Persistencia (placeholder)
- `Kidzania.Day2.Api.Tests` - 2 tests de lógica

**Flujo de aprendizaje:**
1. Contrato OpenAPI como fuente de verdad
2. SpecKit para convertir spec a tareas
3. Seguridad aplicada (API Key, RateLimiting)
4. MCP y gobierno de herramientas
5. Stress testing con k6
6. CI/CD y quality gates

---

## 🚀 Quick Start

### Compilar

```powershell
cd C:\Pablo\proyectos\Workshop\Kidzania
dotnet build Kidzania.Copilot.Workshop.sln
```

### Tests

```powershell
dotnet test Kidzania.Copilot.Workshop.sln
```

### Ejecutar Day1

```powershell
dotnet run --project Practica/Day1/Kidzania.Day1.Api/Kidzania.Day1.Api.csproj
# http://localhost:5001/swagger
```

### Ejecutar Day2

```powershell
dotnet run --project Practica/Day2/Kidzania.Day2.Api/Kidzania.Day2.Api.csproj
# http://localhost:5002/swagger
# Header: X-Api-Key: shared-key
```

---

## 📐 Arquitectura Limpia

Ambas APIs siguen **Clean Architecture** con 4 capas:

```
   ┏━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━┓
   ┃  Api Layer (HTTP/Contracts)  ┃
   ┗━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━┛
              ↓ depends on
   ┏━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━┓
   ┃  Application (Servicios)     ┃
   ┗━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━┛
              ↓ depends on
   ┏━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━┓
   ┃  Infrastructure (BD, etc)    ┃
   ┗━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━┛
              ↓ depends on
   ┏━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━┓
   ┃  Domain (Entidades puras)    ┃
   ┗━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━┛
```

**Regla de oro:** Domain nunca depende de nada arriba.

Para profundizar → [ARQUITECTURA_LIMPIA.md](ARQUITECTURA_LIMPIA.md)

---

## 🧪 Tests

Tests unitarios sin dependencias de HTTP o BD:

```csharp
// ✅ Testea Application (lógica pura)
[Fact]
public void CreateBooking_ReturnsCreated_WhenRequestIsValid()
{
    var service = new WorkshopOperationsService();
    var result = service.CreateBooking(request);
    Assert.True(result.Success);
}
```

**Estado:**
- Day1: 2/2 tests pasando ✅
- Day2: 2/2 tests pasando ✅

---

## 🔄 Flujo Típico: Agregar Feature con Copilot

1. **Definir objetivo** (una frase)
   ```
   "Agregar validación de edad mínima en reservas"
   ```

2. **Copilot propone** cambios en Application.Services

3. **Revisar diff** antes de aceptar

4. **Correr tests**
   ```powershell
   dotnet test ...
   ```

5. **Refactor si necesario**

6. **Commit y push**

---

## 📚 Documentación

- **[ARQUITECTURA_LIMPIA.md](ARQUITECTURA_LIMPIA.md)** - Guía detallada de capas y responsabilidades
- **[../../REFACTORING_ARQUITECTURA_LIMPIA.md](../../REFACTORING_ARQUITECTURA_LIMPIA.md)** - Resumen de cambios
- **[../../RESUMEN_REFACTORING.md](../../RESUMEN_REFACTORING.md)** - Status de compilación y tests

---

## 🎓 Para el Workshop

**Instructor (antes de exponer):**
```powershell
# Terminal en Kidzania root
cd C:\Pablo\proyectos\Workshop\Kidzania

# Validar que todo funciona
dotnet build Kidzania.Copilot.Workshop.sln
dotnet test Kidzania.Copilot.Workshop.sln

# Levantar Day1 para demostración
dotnet run --project Practica/Day1/Kidzania.Day1.Api/Kidzania.Day1.Api.csproj
```

**Estudiantes:**
- Abrir `01-Guion-Dia1.html` o `02-Guion-Dia2.html`
- Seguir prompts paso a paso
- Experimentar con Copilot Chat
- Revisar cambios antes de aceptar

---

## ✨ Ventajas de Esta Estructura

✅ **Testeable:** Tests de Application sin HTTP/BD
✅ **Mantenible:** Cada capa tiene responsabilidad clara
✅ **Escalable:** Agregar persistencia sin tocar Application
✅ **Profesional:** Sigue estándares de industria
✅ **Educativo:** Demuestra arquitectura real

---

**Versión:** 2.0 (Arquitectura Limpia)  
**Última actualización:** 2026-07-15  
**Estado:** ✅ Listo para workshop
