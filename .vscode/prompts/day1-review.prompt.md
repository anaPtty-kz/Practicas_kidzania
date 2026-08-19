---
mode: 'ask'
description: 'Workshop Day1 — code review contra estándares del taller'
---

Actúa como reviewer senior del Workshop Kidzania Day1.

Revisa el archivo activo y valida los siguientes criterios:

1. **Contratos OpenAPI completos**: ¿Cada endpoint tiene `WithName`, `WithSummary`, `WithDescription` y `WithOpenApi()`?
2. **Validaciones de entrada**: ¿Se validan todos los campos obligatorios antes de operar?
3. **Status codes correctos**: `200` GET, `201` POST creación, `400` validación, `404` no encontrado, `409` conflicto
4. **Thread-safety**: ¿Las operaciones sobre colecciones compartidas usan `lock (_sync)`?
5. **Naming conventions**: PascalCase en clases/métodos, camelCase en variables locales

Devuelve una tabla con columnas:
| Criterio | Estado | Problema encontrado | Fix sugerido |

Luego lista las correcciones ordenadas por prioridad (P1 bloqueante → P3 nice to have).
