# CLAUDE.md

Guía de trabajo para este repositorio. Si algo de aquí deja de ser cierto, corrígelo en el mismo cambio.

## Proyecto

Mod no oficial para *Warhammer 40,000: Dawn of War IV* que mejora la experiencia en pantallas 32:9.
Es un mod propio, con código nuestro, pensado para publicarse a la comunidad.

- El repositorio vive en la raíz de la instalación del juego (junto a `Addressables/`, `DawnOfWar4/`, etc.).
- `.gitignore` es una lista blanca: lo ignora todo y cada archivo o carpeta del mod se añade a mano.
- Nunca se sube al repo ningún archivo del juego ni nada generado a partir de él.

## Alcance

1. **HUD de partida**: todos sus elementos dentro de un área centrada de 21:9 (aspecto configurable).
2. **Menús, mapa de campaña e interfaz del pintor de ejércitos**: centrados en la misma área.
3. **Cinemáticas**: los vídeos pregrabados se ven completos, al mayor tamaño posible, con barras
   laterales en vez de recortados. Si existen escenas en tiempo real, se les aplica Hor+.
4. **Unidad del pintor de ejércitos y fondo del menú principal**: Hor+ en su cámara, porque salen con demasiado zoom.
5. **Pantallas de carga**: texto y barra dentro del área centrada e ilustración entera, sobre una copia difuminada suya.

Fuera de alcance salvo petición expresa: desbloqueo de resoluciones (ya admite 5120×1440) y opciones que nadie haya pedido.

## Fases

Cada fase termina con algo que el usuario puede probar en el juego. **Fase actual: 3.**

1. **Cimientos y cinemáticas** (cerrada el 2026-12-05): cargador propio, esqueleto con CI, `Core` con
   tests, plugin mínimo y vídeos pregrabados completos. Verificado con capturas del prólogo a 5120×1440.
2. **Interfaz centrada**
   - HUD de partida en todas las facciones; menús, mapa de campaña e interfaz del pintor, con aspecto
     objetivo ajustable y un interruptor por funcionalidad.
   - Verificado con capturas: HUD en las cuatro facciones, menús y pintor. El mapa de campaña se centra a ciegas.
3. **Cámaras y publicación**
   - Hor+ en la unidad del pintor y el fondo del menú, y pantallas de carga con fondo difuminado (verificado con capturas).
   - Fallo seguro en cada parche y aviso de build no probada.
   - README con instalación y compatibilidad, licencia, zip y versión 1.0.0 en GitHub Releases.
   - Cierre: la lista de comprobación manual completa pasa y la 1.0.0 está publicada.

## Datos del juego

- Unity 6000.3.23f1, IL2CPP (metadatos v39), HDRP, DOTS. Build de referencia: `7037.119288` (`version.txt`).
- Builds probadas: la lista está en `GameBuild.Tested` (`Core`); hoy `7015.119086` y `7037.119288`.
- Se trabaja siempre con la última build del juego; nunca se baja de versión para que algo funcione.
- El ejecutable y `GameAssembly.dll` están en `DawnOfWar4/`; BepInEx se instala ahí.
- El código del juego está en `Assembly-CSharp`, `KingArt.*` y `Dow4.*`. Pantalla de referencia: 5120×1440.

Vídeos (verificado en el juego):

- `MovieManager.PlayMovie` abre la ventana `MoviePlayerWindow`; reproduce `VideoPlayerBinding` (`Assembly-CSharp`)
  con un `VideoPlayer` en `CameraNearPlane` y `FitHorizontally`, que es lo que recorta. Clips CGI: 3840×2160.
- `Cinematics/WholeVideoPatch` lo deja en `FitInside` desde `LateUpdate` (el enganche a `Play` no se dispara).
- Los vídeos de tutoriales y ajustes van a texturas de 1920×1080 dentro de su ventana y no se tocan.

Interfaz (verificado en el juego):

- Cada ventana es `WindowContainer/<Id>`: un canvas a pantalla completa que nace vacío y, al cargarse,
  tiene un único hijo estirado con toda su interfaz. El HUD es `InGameHud`, con un hijo por facción.
- `Ui/CenteredWindowsPatch` estrecha ese hijo al área centrada desde `CanvasScaler.Handle` y lo recorta
  (`RectMask2D`), porque el juego esconde paneles deslizándolos fuera de la pantalla.
- La lista blanca `UiWindows` (`Core`) decide qué ventanas se centran; tres siguen sin verse en el juego.
- A 32:9 el juego usa su diseño de 21:9 (`GraphicSettingsManager.UpdateAspectRatio`) y no centra nada.
- `LoadingMenu` (pantalla de carga): el texto, la barra y la lista de jugadores van al área; la ilustración (16:10) pasa a
  `FitInParent` sobre una copia difuminada (`BlurredBackdrop`) y los degradados llegan al borde real (`ExtendedBackground`).

Cámaras (verificado en el juego; todas físicas, con sensor 24,89×18,66):

- `CAM_Ingame_RTS` (partida y escenas en tiempo real, vistas bien en el prólogo) encaja con `Overscan`: ya es Hor+ y no se toca.
- `ArmyPainter_CAM(Clone)` y `Worldmap_CAM` (fondo del menú y mapa de campaña) encajan el ancho del sensor y a 32:9
  amplían. `Cameras/` les da el sensor del aspecto objetivo y `Overscan` en `CameraManager.Enable…Camera`. Zoom por distancia.

Pistas ya localizadas (verificar antes de parchear):

- Mapa de campaña: `Dow4.WorldMap`, `Dow4.PlanetView`, `Assets.Code.Campaign.*`. Interfaz: `KingArt.Ui` (MVVM), uGUI y TextMeshPro.
- Los miembros generados por el compilador cambian de nombre en interop: `<M>b__12_0` pasa a `_M_b__12_0`.

Dónde mirar:

- `%USERPROFILE%\AppData\LocalLow\KingArt GmbH\DawnOfWar4\Player.log`: log de Unity, con trazas del juego.
- `DawnOfWar4/BepInEx/LogOutput.log`: log del cargador y de nuestro plugin, sin los mensajes de Unity.
- `%USERPROFILE%\Documents\DawnOfWar4\game_settings.json`: ajustes del jugador.
- `DawnOfWar4/BepInEx/interop/`: ensamblados con las firmas del juego, sin cuerpos de métodos. Se listan con
  Mono.Cecil (viene en `BepInEx/core`); el montaje de los prefabs solo se ve con un diagnóstico en el juego.

## Stack

| Pieza | Elección |
|---|---|
| Cargador | BepInEx 6 be.793 (IL2CPP) oficial con `LibCpp2IL` recompilado; lo monta `tools/Install-Loader.ps1` |
| Lenguaje y SDK | C#, .NET SDK 10 |
| Parcheo | Harmony + Il2CppInterop (incluidos en BepInEx) |
| `Core` | `netstandard2.1`, sin dependencias |
| `Plugin` | `net6.0` (lo impone BepInEx), hereda de `BasePlugin` |
| Tests | `net10.0`, xUnit con sus aserciones; sin librerías de mocks |
| Configuración y log | `ConfigFile` y logger de BepInEx |
| Calidad | `.editorconfig`, `dotnet format`, analizadores de .NET |
| CI | GitHub Actions: formato, compilación y tests de `Core` |
| Publicación | zip todo en uno (cargador con sus licencias y mod), que se extrae junto al `.exe`; se genera en local y se sube a GitHub Releases con `gh` |

El BepInEx estándar no arranca con este juego. `tools/Install-Loader.ps1` corrige las dos causas:

- Cpp2IL rechaza el juego por sus ~870 000 métodos genéricos; el script recompila `LibCpp2IL` con ese límite ampliado.
- Reenviar el log de Unity tira el juego al arrancar; el script deja `UnityLogListening = false`.

El primer arranque (y el siguiente a cada parche) genera `interop` dentro del proceso del juego: tarda
un par de minutos y puede cerrarse por falta de memoria al llegar al menú. Se relanza y va normal.

## Arquitectura

```
src/DoW4.SuperUltrawide.Core/          lógica pura: aspecto, hor+, rectángulos, configuración
src/DoW4.SuperUltrawide.Plugin/        arranque del plugin y parches
    Compat/                            apaños que exige interop (atributos de nullable)
    Cinematics/                        vídeos pregrabados completos
    Ui/                                interfaz centrada: un parche común a todas las ventanas
    Cameras/                           hor+ en las cámaras que encajan el ancho de su sensor
tests/DoW4.SuperUltrawide.Core.Tests/  tests de Core
tools/Install-Loader.ps1               monta el cargador en la carpeta del juego
```

- `Core` no referencia Unity, BepInEx ni el juego. Toda decisión o cálculo vive aquí.
- `Core` nunca lanza: ante datos inválidos devuelve la entrada sin cambios, que equivale a no tocar nada.
- `Plugin` solo lee el estado del juego, llama a `Core` y aplica el resultado. Sin lógica propia. Si Unity
  ya ofrece el modo exacto (como `FitInside` en los vídeos), se usa tal cual, sin pasar por `Core`.
- Cada funcionalidad se desactiva desde la configuración; la interfaz, por grupos (HUD, menús, pintor, pantallas de carga, mapa de campaña), y las cámaras, una a una.
- Nada de 32:9 ni 21:9 escritos a fuego: se calcula desde la resolución real y el aspecto objetivo.
- Fallo seguro: si un parche no encuentra su objetivo, se registra un aviso y esa funcionalidad se
  desactiva. El mod nunca debe tirar el juego.
- Solo se enganchan métodos con cuerpo propio: IL2CPP comparte los triviales y el enganche tira el juego.
- Al arrancar se registra la build del juego y se avisa si no es una build probada.
- Nunca se modifican archivos del juego en disco; todo ocurre en tiempo de ejecución.
- Las referencias a `BepInEx/core` y `BepInEx/interop` salen de `BepInExDir` (`Directory.Build.props`);
  fuera de la carpeta del juego se cambia con la variable de entorno o con `-p:BepInExDir=...`.
- La versión del mod vive solo en `Directory.Build.props`; el plugin la recibe como constante generada.

## Reglas de calidad

- KISS, DRY y YAGNI por encima de todo. Ante la duda, la opción más simple que cumpla.
- Funciones pequeñas: una responsabilidad, unas 20 líneas como máximo y 3 parámetros como máximo.
- Comentarios en minúsculas y en español; explican el porqué, no el qué.
- Idioma: inglés en código e identificadores; español en comentarios, commits, README, documentación,
  mensajes del log y conversación con el usuario.
- Sin números mágicos: constantes con nombre.
- Avisos del compilador tratados como errores y `nullable` activado.
- Sin dependencias nuevas si lo resuelve el SDK o BepInEx.

## Testing

- Toda función de `Core` nace con sus tests.
- Casos mínimos: 16:9, 21:9, 32:9 y límites (resolución más estrecha que el objetivo, valores inválidos).
- `Plugin` no se puede probar sin el juego: se valida con una lista corta de comprobación manual
  (cinemática, HUD en partida, menús, pantalla de carga, mapa de campaña y pintor). El 16:9 lo cubren los tests de `Core`.
- La verificación visual depende de capturas del usuario. No se da por bueno un cambio visual sin ellas.

## Comandos

```powershell
.\tools\Install-Loader.ps1          # monta el cargador; -Force para reinstalar encima
dotnet build
dotnet test
dotnet format --verify-no-changes
.\tools\New-Release.ps1             # deja el zip de publicación en dist\ (juego cerrado y sin la sonda)
```

Compilar `Plugin` requiere el cargador instalado y haber arrancado el juego una vez (para que exista
`BepInEx/interop`). Cada compilación copia el plugin a `BepInEx/plugins/DoW4.SuperUltrawide/` (falla con el juego
abierto). Se lanza con `steam://rungameid/2272360`; la configuración queda en `BepInEx/config/DoW4.SuperUltrawide.cfg`.

## Git

1. Rama por tarea: `feat/…`, `fix/…`, `docs/…`. `main` siempre compila y pasa los tests.
2. Commits [Conventional Commits](https://www.conventionalcommits.org/), con el tipo (y el ámbito, si
   aplica) en inglés y la descripción en español y minúsculas: `feat(hud): centra el hud en 21:9`.
3. Integración: verificación local, push de la rama, PR y `gh pr merge --squash`.
4. Los pasos de la integración se encadenan con `&&` o `set -e`, nunca con `;`. La rama se borra solo
   después de ver el PR en `MERGED`.
5. Commit, push e integración solo cuando el usuario lo pida. Las acciones difíciles de deshacer
   (force-push, reescribir historia) se confirman antes.
6. Cada archivo nuevo del mod se añade a la lista blanca de `.gitignore` en el mismo commit.

## Límites

- No descompilar, copiar ni modificar otros mods ("Centered Main Menu and Hud", "UW Fix", el "BepInEx
  Pack" de Nexus): sus permisos lo prohíben. Sus páginas públicas sí sirven como referencia.
- Los ensamblados de `interop` y cualquier volcado del juego se quedan en local.
- Pedir permiso al usuario antes de descargar cualquier herramienta o archivo.
- El mod es solo visual y de cliente, y no distingue modos de juego. No hay política oficial sobre
  mods en línea: el README debe avisar de que el uso en multijugador es bajo responsabilidad propia.
- El README debe indicar que es incompatible con "Centered Main Menu and Hud" (mueven lo mismo).
- Licencia: MIT (`LICENSE`). Las del cargador van en `THIRD-PARTY-NOTICES.md` y, con su texto, en el zip.

## Incógnitas abiertas

Borrar cada una cuando se resuelva.

- ¿Dónde caen los rótulos (*chyrons*) de los vídeos ahora que hay barras laterales? No se ha visto ninguno.
- Mapa de campaña (*Crusade* en el código): no se ha visto. `Crusade`, `CrusadeSelection`, `CrusadeInGameMenu` y `LoadingCrusadeMenu` se centran a ciegas.
- El botón de captura del pintor está deshabilitado en esta build: cuando funcione, ver si le afecta el Hor+.
