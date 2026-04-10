---
name: c4-container-diagram
description: Genera /docs/c4-model/02-container.md con un diagrama C4 Level 2 en PlantUML usando C4Container, identificando contenedores, tecnologias, responsabilidades, interfaces y protocolos con base en evidencia.
---

# C4 Container Diagram

Analiza la arquitectura del proyecto y genera el diagrama de contenedores C4 Level 2 en `/docs/c4-model/02-container.md`.

## Objetivo

Identificar contenedores reales del sistema: aplicaciones, bases de datos, servicios, mensajeria, APIs y protocolos de comunicacion.

## Reglas obligatorias

- No inventar contenedores.
- Si algo no es claro, marcarlo como `Assumption`.
- Basarse en evidencia del codigo, manifests, config, despliegue y estructura del repo.
- El diagrama debe ser valido en PlantUML.
- Usar sintaxis oficial de C4-PlantUML con `C4Container`.
- Guardar el resultado en `/docs/c4-model/02-container.md`.

## Flujo recomendado

1. Identificar aplicaciones y servicios desplegables.
2. Identificar bases de datos, brokers, caches y APIs.
3. Detectar tecnologias por contenedor.
4. Detectar interfaces expuestas: puertos, endpoints, topics, colas, jobs, cron, CLI.
5. Identificar protocolos de comunicacion como HTTP, HTTPS, gRPC, AMQP, SQL u otros con evidencia.
6. Generar el markdown final.

## Estructura de salida

Usar estas secciones:

```md
# C4 Model - Container

## Descripcion general

## Diagrama PlantUML

## Contenedores

## Tabla de tecnologias por contenedor

## Protocolos de comunicacion

## Consideraciones de deployment

## Suposiciones
```

## Requisitos del diagrama

- Incluir un bloque PlantUML valido usando `C4Container`.
- Modelar solo contenedores con evidencia.
- Incluir relaciones y protocolos solo cuando sean observables o razonablemente demostrables desde el codigo o config.
- Si un contenedor es dudoso, incluirlo solo si queda marcado como `Assumption` en la documentacion.

## Detalle requerido por contenedor

Para cada contenedor documentar:

- Nombre y proposito
- Tecnologia utilizada
- Responsabilidades principales
- Interfaces expuestas

## Comandos a priorizar

```bash
rg --files
rg -n "Dockerfile|docker-compose|kubernetes|helm|deployment|service|containerPort|listen\\(|EXPOSE|grpc|amqp|kafka|rabbit|redis|postgres|mysql|mongodb|nginx|server.port|routes|controller|cron"
```

## Validacion final

- Confirmar que `/docs/c4-model/02-container.md` existe.
- Verificar que el PlantUML use sintaxis C4 valida.
- Verificar que cada contenedor tenga evidencia o este marcado como `Assumption`.
- Verificar que protocolos y tecnologias no hayan sido inferidos sin base.
