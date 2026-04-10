---
name: project-context-doc
description: Analiza un proyecto y genera /docs/context.md con tipo de sistema, dominio de negocio, entry points, modulos principales, flujo general y suposiciones explicitas. Usar UNKNOWN cuando no haya evidencia y no generar diagramas.
---

# Project Context Doc

Analiza el proyecto y genera un archivo markdown estructurado en `/docs/context.md`.

## Objetivo

Documentar el contexto funcional y tecnico minimo del proyecto sin inventar informacion.

## Reglas obligatorias

- No inventar informacion.
- Si falta evidencia, usar `UNKNOWN`.
- Las suposiciones deben ir en una seccion explicita.
- No generar diagramas.
- Guardar el resultado en `/docs/context.md`.

## Flujo recomendado

1. Explorar la estructura del repositorio.
2. Identificar archivos clave como `README`, `package.json`, `pyproject.toml`, `pom.xml`, `build.gradle`, `Dockerfile`, configuraciones de framework y carpetas `src`, `app`, `cmd`, `internal`, `services`, `modules`, `routes`.
3. Inferir el tipo de sistema y el dominio solo si hay evidencia directa.
4. Identificar entry points reales: binarios, `main`, `server`, `index`, rutas de arranque, scripts de inicio, handlers principales.
5. Identificar modulos o subsistemas principales a partir de carpetas y dependencias.
6. Resumir el flujo general del sistema con lenguaje conservador.
7. Escribir `/docs/context.md`.

## Estructura de salida

Usar exactamente estas secciones:

```md
# Context

## 1. Tipo de sistema

## 2. Dominio de negocio

## 3. Entry points

## 4. Modulos principales

## 5. Flujo general del sistema

## 6. Suposiciones explicitas
```

## Guia de contenido

- `Tipo de sistema`: por ejemplo API, web app, CLI, libreria, monolito, microservicio, worker. Si no hay evidencia suficiente, `UNKNOWN`.
- `Dominio de negocio`: describir el negocio solo si aparece en codigo, nombres, docs o config. Si no, `UNKNOWN`.
- `Entry points`: listar archivos, comandos, endpoints o procesos iniciales con evidencia.
- `Modulos principales`: listar carpetas o componentes con breve proposito. Si no es claro, marcar `UNKNOWN`.
- `Flujo general del sistema`: describir el recorrido principal de extremo a extremo sin diagramas.
- `Suposiciones explicitas`: listar cada suposicion como bullet corto y marcarla claramente como suposicion.

## Comandos a priorizar

```bash
rg --files
rg -n "main\\(|createApp|FastAPI|Express|SpringApplication|router|routes|graphql|serve|listen"
find . -maxdepth 3 -type f
```

## Validacion final

Antes de cerrar:

- Confirmar que `/docs/context.md` existe.
- Verificar que no haya diagramas.
- Verificar que toda afirmacion no soportada este marcada como `UNKNOWN` o como suposicion explicita.
