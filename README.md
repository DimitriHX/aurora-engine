# Proyecto-Aurora
Este es un proyecto basado en experiencias personales con el fin de fomentar la experimentacion de construir un sistema con ingenieria simple y dejando de lado la complicidad a largo plazo.
El repositorio tiene como nombre clave Project Aurora donde es un RPG 2D inspirado en la filosofía técnica de los juegos clásicos de exploración y aventura de la era de consolas basadas en Arquitecturas ARM de la epoca de entre los años 2001 a 2010.
El objetivo principal del proyecto NO es recrear un juego existente, sino estudiar y construir una arquitectura moderna, eficiente y escalable para videojuegos 2D utilizando C# y .NET.

---

# Objetivos

- Construir un motor 2D modular
- Mantener bajo consumo de recursos
- Priorizar simplicidad y mantenibilidad
- Crear una arquitectura desacoplada
- Aprender ingeniería de videojuegos real
- Diseñar herramientas reutilizables
- Permitir escalabilidad futura

---

# Filosofía del Proyecto

El proyecto está basado en varios principios:

- Simplicidad sobre complejidad
- Sistemas reutilizables sobre contenido masivo
- Arquitectura limpia sobre velocidad de desarrollo
- Optimización inteligente sobre desperdicio de recursos
- Desarrollo incremental y modular

---

# Tecnologías

## Lenguaje Inicial
- C#

## Lenguaje a Largo Plazo
- Sin definir

## Framework
- MonoGame

## Runtime
- .NET 8

## Control de versiones
- Git
- GitHub

---

# Estado Actual

🚧 En desarrollo temprano

Actualmente el proyecto se encuentra en fase de infraestructura y arquitectura base.

---

# Roadmap Inicial

## Semana 1
- Configuración del repositorio
- Estructura del proyecto
- Configuración MonoGame
- Ventana inicial
- Renderizado básico
- Integración GitHub

## Semana 2
- Sistema de render 2D
- Cámara básica
- Tilemaps

## Semana 3
- Input system
- Entidades básicas
- Colisiones

## Semana 4 en adelante
- Sin definición
---

# Estructura del Proyecto

```text
/docs
/src
/assets
/tools
/tests
```

---

# Objetivo a Largo Plazo

Crear un framework RPG 2D modular capaz de soportar:

- exploración
- tilemaps
- NPCs
- combate por turnos
- herramientas internas
- modding
- exportación multiplataforma
- Implementación de Scripting a de otros lenguajes 

---

# Desarrollo y Multiplataforma (Linux + Windows)

## Prerrequisitos

- [.NET SDK 8.0](https://dotnet.microsoft.com/download) (o superior con soporte de roll-forward).
- **En Linux** (librerías nativas para MonoGame DesktopGL):
  - Ubuntu/Debian: `sudo apt install libsdl2-2.0-0 libopenal1`
  - Arch/CachyOS: `sudo pacman -S sdl2 openal`
  - Fedora: `sudo dnf install SDL2 openal-soft`

## Flujo de Trabajo

### 1. Restaurar herramientas de MonoGame (MGCB)
```bash
dotnet tool restore
```

### 2. Compilar el proyecto completo
```bash
dotnet build AuroraEngine.sln
```

### 3. Ejecutar el juego
```bash
dotnet run --project src/Aurora.Game
```

### 4. Ejecutar pruebas
```bash
dotnet run --project tests/Aurora.Engine.SmokeTests
```

### 5. Edición de contenido (MGCB Editor)
```bash
dotnet mgcb-editor src/Aurora.Game/Content/Content.mgcb
```

### 6. Publicación autocontenida (Distribución)
- **Para Linux**:
  ```bash
  dotnet publish src/Aurora.Game -c Release -r linux-x64 --self-contained
  ```
- **Para Windows**:
  ```bash
  dotnet publish src/Aurora.Game -c Release -r win-x64 --self-contained
  ```

---

# Licencia

[MIT License](LICENSE)
