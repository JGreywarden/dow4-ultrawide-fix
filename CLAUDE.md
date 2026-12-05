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
4. **Unidad del pintor de ejércitos**: Hor+ en su cámara, porque sale con demasiado zoom.

Fuera de alcance salvo petición expresa: pantallas de carga, desbloqueo de resoluciones (el juego
ya admite 5120×1440) y cualquier opción que nadie haya pedido.

## Fases

Cada fase termina con algo que el usuario puede probar en el juego. **Fase actual: 1, sin empezar.**

1. **Cimientos y cinemáticas**
   - Paquete de BepInEx instalado y arrancando con la build de referencia.
   - Esqueleto: `Core`, `Plugin`, tests, `.editorconfig`, CI de `Core` y nombre definitivo del plugin.
   - Plugin mínimo: carga, registra la build del juego y lee su configuración.
   - `Core`: rectángulo centrado, encaje de vídeo sin recorte y Hor+, con sus tests.
   - Vídeos pregrabados completos, con barras laterales.
   - Cierre: el prólogo (`CGI_EP01_Orks`) se ve entero a 5120×1440.
2. **Interfaz centrada**
   - HUD de partida en todas las facciones; menús, mapa de campaña e interfaz del pintor.
   - Aspecto objetivo ajustable y un interruptor por funcionalidad.
   - Cierre: partida, menús, mapa de campaña y pintor con la interfaz centrada; regresión en 16:9.
3. **Cámaras y publicación**
   - Hor+ en la unidad del pintor, en las escenas en tiempo real (si existen) y en la cámara del
     mapa de campaña (si hace falta).
   - Fallo seguro en cada parche y aviso de build no probada.
   - README con instalación y compatibilidad, licencia, zip y versión 1.0.0 en GitHub Releases.
   - Cierre: la lista de comprobación manual completa pasa y la 1.0.0 está publicada.

Si el paquete de BepInEx no arranca con la build actual, se avanza con el esqueleto y `Core`
mientras se resuelve.

## Datos del juego

- Unity 6000.3.23f1, IL2CPP (metadatos v39), HDRP, DOTS. Build de referencia: `7015.119086` (`version.txt`).
- El ejecutable y `GameAssembly.dll` están en `DawnOfWar4/`; BepInEx se instala ahí.
- El código del juego está en `Assembly-CSharp`, `KingArt.*` y `Dow4.*`.
- Pantalla de referencia: 5120×1440.

Pistas ya localizadas (verificar antes de parchear):

- Vídeos: `KingArt.Movies.MovieManager` (`PlayMovie`, `PreloadMovie`), ventana `MoviePlayerWindow`,
  `MoviePlayerWindowViewModel`. El prólogo es el vídeo `CGI_EP01_Orks`.
- Aspecto: `KingArt.Settings.GraphicSettingsManager.UpdateAspectRatio` elige entre diseños 16:9 y 21:9.
- HUD: canvas `InGameHud`, con una raíz por facción (`InGameHud`, `InGameHud_ORK`, ...). Sin verificar.
- Cámara y pintor: `Dow4.Camera`, `KingArt.RTSCamera`, `Dow4.ArmyPainter.*`.
- Mapa de campaña: `Dow4.WorldMap`, `Dow4.PlanetView`, `Assets.Code.Campaign.*`.
- Interfaz: `KingArt.Ui` (MVVM con *bindings*), uGUI y TextMeshPro.
- Los miembros generados por el compilador cambian de nombre en interop: `<M>b__12_0` pasa a `_M_b__12_0`.

Dónde mirar:

- `%USERPROFILE%\AppData\LocalLow\KingArt GmbH\DawnOfWar4\Player.log`: log de Unity, con trazas que
  incluyen nombres de clases y métodos del juego.
- `DawnOfWar4/BepInEx/LogOutput.log`: log del cargador y de nuestro plugin. Los mensajes de Unity no
  aparecen ahí (el paquete desactiva `UnityLogListening`).
- `%USERPROFILE%\Documents\DawnOfWar4\game_settings.json`: ajustes del jugador.
- `DawnOfWar4/BepInEx/interop/`: ensamblados generados con las firmas del juego; se exploran con ILSpy.

## Stack

| Pieza | Elección |
|---|---|
| Cargador | BepInEx 6 be.793 (IL2CPP) mediante el "BepInEx Pack for Dawn of War 4" de Nexus |
| Lenguaje | C# |
| Parcheo | Harmony + Il2CppInterop (incluidos en BepInEx) |
| SDK | .NET SDK 10 |
| `Core` | `netstandard2.1`, sin dependencias |
| `Plugin` | `net6.0` (lo impone BepInEx), hereda de `BasePlugin` |
| Tests | `net10.0`, xUnit con sus aserciones; sin librerías de mocks |
| Configuración y log | `ConfigFile` y logger de BepInEx |
| Calidad | `.editorconfig`, `dotnet format`, analizadores de .NET |
| CI | GitHub Actions: formato, compilación y tests de `Core` |
| Publicación | zip generado en local y subido a GitHub Releases con `gh` |

El BepInEx estándar no funciona con este juego; el paquete es un requisito y no se redistribuye.

## Arquitectura

```
src/<Mod>.Core/          lógica pura: aspecto, hor+, rectángulos, configuración
src/<Mod>.Plugin/        arranque del plugin y parches
    Cinematics/
    Hud/
    Menus/
    CampaignMap/
    ArmyPainter/
tests/<Mod>.Core.Tests/  tests de Core
```

- `Core` no referencia Unity, BepInEx ni el juego. Toda decisión o cálculo vive aquí.
- `Plugin` solo lee el estado del juego, llama a `Core` y aplica el resultado. Sin lógica propia.
- Una carpeta por funcionalidad, cada una desactivable desde el archivo de configuración.
- Nada de 32:9 ni 21:9 escritos a fuego: se calcula desde la resolución real y el aspecto objetivo.
- Fallo seguro: si un parche no encuentra su objetivo, se registra un aviso y esa funcionalidad se
  desactiva. El mod nunca debe tirar el juego.
- Al arrancar se registra la build del juego y se avisa si no es una build probada.
- Nunca se modifican archivos del juego en disco; todo ocurre en tiempo de ejecución.
- Las referencias a `BepInEx/core` y `BepInEx/interop` salen de una única ruta configurable.
- El nombre `<Mod>` está por decidir. No puede ser `DoW4.UltrawideFix` ni `DoW4.CenteredHud`.

## Reglas de calidad

- KISS, DRY y YAGNI por encima de todo. Ante la duda, la opción más simple que cumpla.
- Funciones pequeñas: una responsabilidad, unas 20 líneas como máximo y 3 parámetros como máximo.
- Comentarios en minúsculas y en español; explican el porqué, no el qué.
- Código e identificadores en inglés.
- Sin números mágicos: constantes con nombre.
- Avisos del compilador tratados como errores y `nullable` activado.
- Sin dependencias nuevas si lo resuelve el SDK o BepInEx.

## Testing

- Toda función de `Core` nace con sus tests.
- Casos mínimos: 16:9, 21:9, 32:9 y límites (resolución más estrecha que el objetivo, valores inválidos).
- `Plugin` no se puede probar sin el juego: se valida con una lista corta de comprobación manual
  (cinemática, HUD en partida, menús, mapa de campaña, pintor y regresión en 16:9).
- La verificación visual depende de capturas del usuario. No se da por bueno un cambio visual sin ellas.

## Comandos

Disponibles cuando exista la solución:

```powershell
dotnet build
dotnet test
dotnet format --verify-no-changes
```

Compilar `Plugin` requiere tener el paquete de BepInEx instalado y haber arrancado el juego una vez,
para que exista `BepInEx/interop`.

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

## Idioma

- Inglés: código e identificadores.
- Español: comentarios, commits, README, documentación y conversación con el usuario.

## Límites

- No descompilar, copiar ni modificar otros mods ("Centered Main Menu and Hud", "UW Fix", el paquete
  de BepInEx): sus permisos lo prohíben. Sus páginas públicas sí sirven como referencia.
- Los ensamblados de `interop` y cualquier volcado del juego se quedan en local.
- Pedir permiso al usuario antes de descargar cualquier herramienta o archivo.
- El mod es solo visual y de cliente, y no distingue modos de juego. No hay política oficial sobre
  mods en línea: el README debe avisar de que el uso en multijugador es bajo responsabilidad propia.
- El README debe indicar que es incompatible con "Centered Main Menu and Hud" (mueven lo mismo).
- Licencia: MIT propuesta, pendiente de confirmar y de añadir con la primera versión publicada.

## Incógnitas abiertas

Borrar cada una cuando se resuelva.

- ¿Arranca el paquete de BepInEx con la build `7015`? Está confirmado solo hasta la `6968`.
- ¿Hay cinemáticas en tiempo real dentro de las misiones, además de los vídeos?
- ¿Cómo se monta la cámara de la unidad en el pintor?
- ¿El mapa de campaña necesita algo más que centrar su interfaz (por ejemplo, Hor+ en su cámara)?
- Nombre definitivo del plugin.
