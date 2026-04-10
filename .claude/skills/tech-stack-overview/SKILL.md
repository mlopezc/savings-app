---
name: tech-stack-overview
description: Analiza el proyecto y genera /docs/tech-stack-overview.md con stack tecnologico, versiones, dependencias, justificacion basada en evidencia y un diagrama PlantUML de dependencias principales.
---

# Tech Stack Overview

Analiza el proyecto y genera un documento completo en `/docs/tech-stack-overview.md`.

## Objetivo

Identificar el stack tecnologico real del repositorio usando evidencia directa del codigo y de la configuracion.

## Reglas obligatorias

- No inventar tecnologias que no aparezcan en el codigo o en la configuracion.
- Si algo no se puede confirmar, marcarlo como `UNKNOWN`, `Assumption` o `Not found`, segun corresponda.
- Priorizar evidencia directa del codigo.
- Documentar versiones solo cuando haya evidencia; en caso contrario usar `UNKNOWN`.
- Identificar patrones o arquitectura solo si hay evidencia clara.
- Guardar el resultado en `/docs/tech-stack-overview.md`.

## Archivos a inspeccionar

Explorar primero todos los archivos de configuracion relevantes, incluyendo cuando existan:

- `package.json`
- `package-lock.json`
- `pnpm-lock.yaml`
- `yarn.lock`
- `requirements.txt`
- `pyproject.toml`
- `Pipfile`
- `poetry.lock`
- `pom.xml`
- `build.gradle`
- `build.gradle.kts`
- `gradle.properties`
- `go.mod`
- `Cargo.toml`
- `Gemfile`
- `composer.json`
- `Dockerfile`
- `docker-compose.yml`
- `.github/workflows/*`
- `terraform` o `k8s` manifests

## Flujo recomendado

1. Enumerar configuraciones y manifests.
2. Identificar tecnologias por categoria: frontend, backend, base de datos, infraestructura, testing, build, CI/CD.
3. Extraer versiones cuando sean visibles.
4. Relacionar cada tecnologia con evidencia del codigo o config.
5. Identificar dependencias principales y su proposito.
6. Detectar patrones de diseno y arquitectura solo con evidencia fuerte.
7. Generar el markdown final con un bloque PlantUML valido.

## Estructura de salida

Usar estas secciones:

```md
# Tech Stack Overview

## Resumen ejecutivo del stack

## Tabla de tecnologias por categoria

## Dependencias principales y proposito

## Justificacion tecnica basada en evidencia

## Patrones de diseno y arquitectura

## Diagrama PlantUML de dependencias principales

## Consideraciones de compatibilidad y versiones

## Evidencia revisada
```

## Requisitos del diagrama

- Incluir un diagrama PlantUML valido.
- Puede ser de tipo `component` o `flow`.
- Basarse solo en dependencias o relaciones observables.
- Si faltan relaciones, reducir el diagrama en vez de inventar.

## Tabla recomendada

Incluir columnas similares a:

- Categoria
- Tecnologia
- Version
- Evidencia
- Estado

## Comandos a priorizar

```bash
rg --files
rg -n "dependencies|devDependencies|require|plugins|image:|FROM |version|spring|express|react|vue|angular|next|nuxt|django|fastapi|flask|rails|laravel"
```

## Validacion final

- Confirmar que `/docs/tech-stack-overview.md` existe.
- Verificar que cada tecnologia listada tenga evidencia.
- Verificar que versiones desconocidas aparezcan como `UNKNOWN`.
- Verificar que el diagrama PlantUML sea sintacticamente consistente.
