# Implementation.md — Aurora Engine: Reestructura multiplataforma y anti-spaghetti

> Decisiones base acordadas: **Linux + Windows**, **.NET 8 LTS**, **NUnit**, **MonoGame.Framework.DesktopGL 3.8.4.1**.
> Alcance: reestructura + limpieza + multiplataforma. Sin gameplay nuevo.

## 1. Visión

Pasar de proyecto creado en Visual Studio / Windows a repo multiplataforma Linux + Windows, con arquitectura desacoplada que evite código spaghetti.

Principios no negociables:

1. `Game -> Engine -> Core`, nunca al revés.
2. `Core` NO depende de MonoGame ni de `Microsoft.Xna.Framework`.
3. Ninguna `Scene` hace `new` de sistemas, ni lee archivos, ni hardcodea rutas/números.
4. Contenido data-driven: JSON + config, no constantes en código.
5. Todo cambio se verifica con `dotnet build + dotnet test` en Linux y Windows.

## 2. Diagnóstico actual (punto de partida verificado)

- Atadura Windows: `src/Aurora.Game/Aurora.Game.csproj:3` usa `WinExe`, `app.manifest`, `Icon.ico/bmp`, referencia `Content\Content.mgcb` con `\`, `AuroraEngine.sln:8,10,12` con rutas `src\...`.
- Versiones inconsistentes: `Engine/Core` pin `3.8.4.1`, `Game` usa `3.8.*`.
- `Core` vacío (0 `.cs`) pero con `PackageReference MonoGame.Framework.DesktopGL`, viola `docs/ARQUITECTURE.md:50-52`.
- God-class: `src/Aurora.Game/Scenes/WorldScene.cs` (237 líneas) carga mapa + player + input + cámara + draw. Hardcodes: `Content/Maps/test_map.json:98`, capas `Base/Ground/Objects/Top:110-113`, `new Vector2(640,360):234`, `Vector2(128,128):123`, `32x32/2 frames:130-133`.
- Calidad: campos públicos mutables (`Transform`, `MovementComponent`, `AnimationComponent.isMoving`), `TileMap._collisions` público, `null!` en `GameRoot.cs:17-21` y `WorldScene.cs:31-37`, bloque comentado muerto en `TileRenderer.cs:16-44`, `TextureRenderer.cs` sin uso, `SetCollision/GetTiles` sin validación de rango.
- Tests: `tests/Aurora.Engine.SmokeTests` es consola `Exe` sin framework (58 líneas, solo movimiento + colisión).
- Repo: `obj/` + `src/temp.tmp` + `assets/temp.tmp` + `tests/temp.test` trackeados, `.github/workflows/temp,tmp` vacío, doble `.config/dotnet-tools.json`, `DECISIONS.md` / `ROADMAP.md` / `LICENSE` vacíos.

## 3. Estructura objetivo

```text
/Implementation.md
/Directory.Build.props
/.editorconfig
/.config/dotnet-tools.json        # único, en raíz
/.github/workflows/ci.yml         # build+test linux+windows
/docs/ARCHITECTURE.md             # renombrado desde ARQUITECTURE.md
/docs/DECISIONS.md                # ADRs
/src/Aurora.Core/                 # puro, sin MonoGame
  Math/, Events/, IO/, Logging/, Results/
/src/Aurora.Engine/               # reutilizable, no conoce Game
  Assets/ Camera/ Input/ Physics/ Rendering/ Scenes/ Systems/ Tilemaps/
/src/Aurora.Game/                 # composición + contenido
  Composition/                    # factories, bootstrap, DI ligera
  Scenes/                         # solo orquestan
  Content/game.json               # definición de mapa, capas, player
/tests/Aurora.Engine.Tests/       # NUnit
```

## 4. Fase 0 — Limpieza git y base (prerrequisito)

Objetivo: repo reproducible desde `git clone`.

Tareas:

- [x] `git rm --cached` de `**/obj/**`, `**/bin/**`, `src/temp.tmp`, `assets/temp.tmp`, `tests/temp.test`, `.github/workflows/temp,tmp`.
- [x] Borrar físicos esos `.tmp` / `.test` vacíos.
- [x] Endurecer `.gitignore`: ya cubre `[Oo]bj/`, `[Bb]in/`, `.vs/`, `*.tmp`; verificar que no haya excepciones con `!` que lo rompan.
- [x] Dejar un solo `.config/dotnet-tools.json` en raíz con `dotnet-mgcb-editor 3.8.4.1`.
- [x] Crear `Directory.Build.props` en raíz:

```xml
<Project>
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
    <EnforceCodeStyleInBuild>true</EnforceCodeStyleInBuild>
  </PropertyGroup>
</Project>
```

- [x] Crear `.editorconfig` global (file-scoped namespaces, `PascalCase` propiedades, `readonly` donde aplique).
- [x] Definir `LICENSE` (sugerido MIT) y actualizar `README.md:112` que hoy dice `Pendiente.`

Verificación:

```bash
git status --short
dotnet build AuroraEngine.sln
```

Aceptación: `git status` limpio tras `build`, sin `obj/` ni `*.tmp` en `git ls-files`.

## 5. Fase 1 — Multiplataforma Linux + Windows (.NET 8)

No se cambia de motor. `DesktopGL` ya es cross-platform; lo que se corrige es empaquetado y rutas.

Tareas:

- [x] `src/Aurora.Game/Aurora.Game.csproj`:
  - `WinExe` -> `Exe` (permite correr en Linux; en Windows sigue abriendo ventana si `UseWindowsForms` no aplica a MonoGame, `Exe` es lo correcto dual).
  - Condicionar artefactos solo-Windows:

```xml
<PropertyGroup Condition="'$(OS)' == 'Windows_NT'">
  <ApplicationManifest>app.manifest</ApplicationManifest>
  <ApplicationIcon>Icon.ico</ApplicationIcon>
</PropertyGroup>
```

  - Cambiar `Content\Content.mgcb` -> `Content/Content.mgcb`, `Content\TileSets\` -> `Content/TileSets/`.
  - Pinear `MonoGame.Framework.DesktopGL` y `MonoGame.Content.Builder.Task` a `3.8.4.1` (igual que Engine/Core).
- [x] `AuroraEngine.sln`: normalizar separadores a `/`, dejar solo `Any CPU` (eliminar mapeos `x64/x86` redundantes que hoy apuntan a `AnyCPU`).
- [x] Añadir `global.json` con SDK 8.x para fijar toolchain.
- [x] `.vscode/launch.json` + `tasks.json` dual: perfil `Run Linux` (`dotnet run --project src/Aurora.Game`) y `Run Windows` equivalente.
- [x] Documentar flujo content: `dotnet tool restore`, `dotnet mgcb-editor`, `dotnet build`, `dotnet run`, `dotnet publish -r linux-x64 --self-contained`, `dotnet publish -r win-x64 --self-contained`.

Verificación:

```bash
dotnet tool restore
dotnet build AuroraEngine.sln
dotnet run --project src/Aurora.Game
dotnet publish src/Aurora.Game -r linux-x64 --self-contained
dotnet publish src/Aurora.Game -r win-x64 --self-contained
```

Aceptación: build + run OK en Ubuntu y Windows 10/11, sin tocar código entre OS.

## 6. Fase 2 — Core puro sin MonoGame (anti-spaghetti estructural)

Objetivo: cumplir `docs/ARQUITECTURE.md`: Core sin dependencia gráfica.

Tareas:

- [x] Quitar `PackageReference MonoGame.Framework.DesktopGL` de `src/Aurora.Core/Aurora.Core.csproj`.
- [x] Mover a Core (sin `Microsoft.Xna.Framework`):
  - `Direction` (desde `Engine/Entities/Direction.cs`).
  - `BoundingBox` como `readonly struct` con validación.
  - `Transform` con propiedades `{ get; set; }`, no campos públicos.
  - `Result<T>` / `GameError` para reemplazar `throw InvalidDataException` dispersos.
  - `ILogger`, `IFileSystem` (abstrae `File.ReadAllText` que hoy está acoplado en `MapLoader`), helpers math.
- [x] Regla: prohibido `using Microsoft.Xna.Framework` en `Aurora.Core`. Verificar con:

```bash
rg "Microsoft.Xna.Framework" src/Aurora.Core || echo "Core limpio"
```

- [x] `Engine` adapta `using Aurora.Core;`, `Game` no usa tipos internos de Engine directamente.

Aceptación: `dotnet build` pasa, `rg` no encuentra referencia gráfica en Core, `Engine -> Core` sin ciclos.

## 7. Fase 3 — Desacoplar WorldScene (núcleo anti-spaghetti)

`WorldScene.cs` actual concentra 5 responsabilidades. Se divide en composición + sistemas.

Tareas:

- [x] Crear `src/Aurora.Game/Content/game.json`:

```json
{
  "map": { "name": "world", "path": "Content/Maps/test_map.json", "collisionLayer": "Collision" },
  "tilesets": { "../tileset4.tsx": "Textures/tileset" },
  "layers": ["Base", "Ground", "Objects", "Top"],
  "player": { "spawn": [128, 128], "frameWidth": 32, "frameHeight": 32, "frameCount": 2, "texture": "Textures/player" },
  "viewport": { "width": 1280, "height": 720 }
}
```

- [x] Crear `src/Aurora.Game/Composition/`:
  - `MapBootstrap.cs`: lee `game.json` -> `TileMapManager.Add()` -> devuelve `TileMapResource`. Sin hardcodes.
  - `PlayerFactory.cs`: crea `SpriteEntity` + `MovementComponent` + `AnimationComponent` desde config.
  - `ServiceRegistry.cs`: DI ligera manual (`AssetManager`, `CollisionSystem`, `MovementSystem`, `AnimationSystem`, `TileRenderer`, `EntityRenderer`). Sin contenedor externo por simplicidad.
  - `CameraController.cs`: `CenterOn(playerPos, viewportSize)`; elimina `new Vector2(640,360)` mágico, usa tamaño real de ventana.
- [x] Crear `PlayerControllerSystem.cs` en Engine o Game: reemplaza `TryGetMovementDirection` (30 líneas de `if Pressed/Down`) por tabla de prioridad + estado `Pressed > Down`.
- [x] Refactor `GameRoot.cs`: inyección por ctor, eliminar `= null` + `null!` (`GameRoot.cs:17-21`), crear servicios en `Initialize()`, `SceneManager` con interfaz `IScene`.
- [x] Refactor `WorldScene.cs`: solo `Load/Update/Draw` orquestando servicios inyectados. Meta: <120 líneas, 0 `new Dictionary`, 0 rutas literales.

Antes (actual):

```csharp
_world = tileMapManager.Add("world", new TileMapDefinition("Content/Maps/test_map.json", ...));
_camera.Position = _player.Transform.Position - new Vector2(640, 360);
```

Después (objetivo):

```csharp
_world = _mapBootstrap.Load("world");
_cameraController.CenterOn(_player.Transform.Position);
```

Aceptación: `WorldScene` sin literales de rutas/capas, testeable sin `SpriteBatch` real.

## 8. Fase 4 — Endurecer Engine

Tareas:

- [x] Renombrar `AnimationComponent.isMoving` -> `IsMoving` (PascalCase).
- [x] `TileLayer.Tiles`, `TileMap._collisions`: exponer como propiedades, `private readonly`, validar rango y lanzar `ArgumentOutOfRangeException` en `GetTile/SetTile/SetCollision`. Hoy pueden dar `IndexOutOfRange`.
- [x] Documentar decisión `TileMap.IsSolid(x,y)` devuelve `true` fuera de rango (bordes sólidos).
- [x] `AssetManager`: `Load<T>(string)` genérico + `IDisposable` (`Content.Unload()` + `Dispose`), mantener cache `Dictionary<string,object>`.
- [x] Borrar bloque comentado `TileRenderer.cs:16-44`, `using System.Diagnostics` sin uso, decidir `TextureRenderer.cs`: borrar si `EntityRenderer + TileRenderer` lo cubren.
- [x] `InputManager`: extraer interfaz `IInputState` para poder mockear en tests (hoy llama `Keyboard.GetState()` directo).
- [x] `Camera2D`: añadir `ViewportSize + Zoom`, mantener snap a `int` para pixel-art.

Aceptación: sin warnings con `TreatWarningsAsErrors`, sin código muerto comentado.

## 9. Fase 5 — Tests NUnit + CI

Reemplaza SmokeTests-consola por proyecto real.

Tareas:

- [ ] Crear `tests/Aurora.Engine.Tests/Aurora.Engine.Tests.csproj` (`NUnit3TestAdapter`, `NUnit`, `Microsoft.NET.Test.Sdk`), `TargetFramework net8.0`.
- [ ] Migrar asserts de `tests/Aurora.Engine.SmokeTests/Program.cs` a:
  - `MovementSystemTests`: paso grid `32px`, snap, bloqueo por `SetCollision(2,0,true)`.
  - `CollisionSystemTests`: esquinas, bordes fuera de rango.
  - `MapLoaderTests`: JSON válido, `infinite=true` rechazado, `orientation!=orthogonal` rechazado, `TileWidth!=TileHeight` rechazado.
  - `TileSetTests`: `FirstGid-1`, `TryResolveTile`.
  - `AnimationSystemTests`: `Direction -> row`, reset cuando `!IsMoving`.
- [ ] Borrar `Aurora.Engine.SmokeTests` (Exe) del `.sln` tras migrar.
- [ ] Crear `.github/workflows/ci.yml`:

```yaml
name: ci
on: [push, pull_request]
jobs:
  build-test:
    strategy:
      matrix:
        os: [ubuntu-latest, windows-latest]
    runs-on: ${{ matrix.os }}
    steps:
      - uses: actions/checkout@v4
      - uses: actions/setup-dotnet@v4
        with: { dotnet-version: '8.0.x' }
      - run: dotnet build AuroraEngine.sln -c Release
      - run: dotnet test AuroraEngine.sln -c Release --no-build
```

Verificación:

```bash
dotnet test AuroraEngine.sln -c Release
```

Aceptación: `dotnet test` verde en Linux y Windows, cobertura de `Movement/Collision/MapLoader` al 100% de ramas críticas.

## 10. Fase 6 — Docs y convenciones

- [ ] Renombrar `docs/ARQUITECTURE.md` -> `docs/ARCHITECTURE.md` (mantener redirect o nota), corregir referencias.
- [ ] Completar `docs/DECISIONS.md` con ADRs:
  - ADR-001: Linux + Windows (no macOS por ahora).
  - ADR-002: quedarse en .NET 8 LTS.
  - ADR-003: NUnit sobre xUnit/MSTest.
  - ADR-004: `Exe` + manifest condicional.
  - ADR-005: Core sin MonoGame.
- [ ] Actualizar `docs/TILEMAPS.md` con nuevo flujo `game.json`.
- [ ] Actualizar `README.md`: requisitos por OS (`libSDL2`, `libopenal` en Linux), comandos `tool restore/build/run/test/publish`.
- [ ] Añadir regla de commits (Conventional Commits `feat:`, `fix:`, `refactor:`) para reemplazar `XD`, `importante xd`.

## 11. Orden de ejecución sugerido

1. Fase 0 (limpieza) — desbloquea todo.
2. Fase 1 (multiplataforma) — valida que compila en ambos OS antes de refactorizar.
3. Fase 2 (Core) + Fase 4 (Engine) — en paralelo, sin cambiar comportamiento.
4. Fase 3 (WorldScene) — el cambio grande, solo cuando 1-2 están verdes.
5. Fase 5 (NUnit + CI) — protege refactors.
6. Fase 6 (Docs) — cierra.

Si hay poco tiempo: hacer `0 -> 1 -> 5 mínimo (solo Movement/Collision) -> 3 parcial (solo game.json + CameraController)`.

## 12. Criterios de done global

- `dotnet build + dotnet test` verde en `ubuntu-latest` y `windows-latest`.
- `git ls-files` sin `obj/`, `bin/`, `*.tmp`.
- `Core` sin `Microsoft.Xna.Framework`.
- `WorldScene < 120 líneas`, sin rutas ni números mágicos.
- `dotnet publish -r linux-x64` y `-r win-x64` generan binarios que abren ventana 1280x720 con mapa + player movible.
