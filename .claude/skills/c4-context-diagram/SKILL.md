---
name: c4-context-diagram
description: Genera /docs/c4-model/01-context.md con un diagrama C4 Level 1 en PlantUML usando C4Context, basado en evidencia del proyecto, sin inventar actores ni sistemas externos.
---

# C4 Context Diagram

Analiza el proyecto y genera el diagrama de contexto C4 Level 1 en `/docs/c4-model/01-context.md`.

## Objetivo

Identificar el sistema principal, actores externos, sistemas externos y relaciones principales basadas en evidencia real del proyecto.

## Reglas obligatorias

- No inventar actores ni sistemas.
- Si no hay evidencia suficiente, marcar como `Assumption`.
- Basarse en endpoints, integraciones, configuraciones, clientes HTTP, SDKs, colas, webhooks o docs del repo.
- El diagrama debe ser valido en PlantUML.
- Usar sintaxis oficial de C4-PlantUML con `C4Context`.
- Guardar el resultado en `/docs/c4-model/01-context.md`.

## Flujo recomendado

1. Identificar el sistema principal a partir del repo.
2. Buscar actores externos en auth, roles, UI, docs, endpoints y flujos de negocio.
3. Buscar sistemas externos en SDKs, variables de entorno, clientes HTTP, colas, webhooks, OAuth, storage o pagos.
4. Identificar flujos de datos principales.
5. Generar el markdown con el bloque PlantUML y tablas explicativas.

## Estructura de salida

Usar estas secciones:

```md
# C4 Model - Context

## Descripcion del sistema y sus limites

## Diagrama PlantUML

## Actores externos

## Sistemas externos

## Relaciones del diagrama

## Suposiciones
```

## Requisitos del diagrama

- Incluir un bloque PlantUML valido usando C4-PlantUML.
- Usar `Person`, `System`, `System_Ext`, `Rel` y equivalentes oficiales cuando apliquen.
- Si el nombre del proyecto no es claro, usar el nombre del repositorio o marcar la denominacion como `Assumption`.
- No agregar relaciones no observables.

## Tablas requeridas

- Tabla de actores externos con responsabilidades.
- Tabla de sistemas externos con proposito.
- Explicacion textual de cada relacion incluida en el diagrama.

## Comandos a priorizar

```bash
rg --files
rg -n "auth|login|user|admin|customer|client|webhook|oauth|stripe|s3|queue|kafka|rabbit|sns|sqs|grpc|axios|fetch\\(|resttemplate|feign|httpx|requests"
```

## Validacion final

- Confirmar que `/docs/c4-model/01-context.md` existe.
- Verificar que el PlantUML use sintaxis C4 valida.
- Verificar que cada actor, sistema o relacion tenga evidencia o este marcado como `Assumption`.
