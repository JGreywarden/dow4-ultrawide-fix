# DoW4 Super Ultrawide

[![CI](https://github.com/JGreywarden/dow4-ultrawide-fix/actions/workflows/ci.yml/badge.svg)](https://github.com/JGreywarden/dow4-ultrawide-fix/actions/workflows/ci.yml)
[![Última versión](https://img.shields.io/github/v/release/JGreywarden/dow4-ultrawide-fix?label=versi%C3%B3n)](https://github.com/JGreywarden/dow4-ultrawide-fix/releases/latest)
[![Licencia: MIT](https://img.shields.io/badge/licencia-MIT-blue.svg)](LICENSE)

Mod no oficial para ***Warhammer 40,000: Dawn of War IV*** que hace el juego cómodo en pantallas
superultrapanorámicas (32:9).

El juego admite 5120×1440, pero reparte la interfaz por los extremos de la pantalla, recorta los
vídeos y amplía de más algunas cámaras. Este mod lo corrige sin tocar ningún archivo del juego: todo
ocurre en memoria mientras juegas y se quita borrando unas carpetas.

## Qué hace

| | Sin el mod | Con el mod |
|---|---|---|
| **HUD de partida** | Paneles pegados a los dos extremos de la pantalla | Todo el HUD dentro de un área centrada de 21:9 |
| **Menús** | Botones y paneles repartidos por los extremos | Centrados en la misma área |
| **Pintor de ejércitos** | Interfaz en los extremos y la unidad con demasiado zoom | Interfaz centrada y la unidad a su tamaño (Hor+) |
| **Menú principal** | El planeta del fondo, ampliado y recortado | Encuadre correcto (Hor+) |
| **Cinemáticas** | Vídeos recortados por arriba y por abajo | Vídeos completos, con barras a los lados |
| **Pantallas de carga** | Ilustración recortada y texto en el borde | Ilustración entera sobre un fondo difuminado; texto y barra centrados |

Además:

- **Aspecto ajustable.** El área centrada es de 21:9 por defecto y se puede cambiar (16:9, 3440:1440, 2.37…).
- **Un interruptor por función.** Cada arreglo se apaga por separado desde un archivo de configuración.
- **Nada escrito a fuego.** Todo se calcula con la resolución real, así que también sirve en otras
  resoluciones más anchas que el aspecto elegido.
- **A prueba de fallos.** Si un arreglo no encuentra lo que busca (por ejemplo, tras un parche del
  juego), se desactiva solo, deja un aviso en el registro y el juego sigue funcionando.

> [!NOTE]
> En una pantalla que no sea más ancha que el aspecto elegido (16:9 o 21:9 con el valor por defecto)
> el mod no cambia nada, salvo los vídeos, que se muestran completos.

## Requisitos

- *Warhammer 40,000: Dawn of War IV* en Steam, en Windows de 64 bits.
- Conexión a internet en el primer arranque: el cargador descarga unas bibliotecas de Unity.
- Probado con la build `7037.119288` del juego a 5120×1440. Con otra build el mod avisa en el
  registro y lo normal es que siga funcionando.

## Instalación

El zip lo trae todo: el mod y el cargador que necesita ([BepInEx](https://github.com/BepInEx/BepInEx)
6, con un ajuste imprescindible para este juego). No hay que instalar nada más ni tocar archivos del juego.

### Paso a paso

1. **Descarga** `DoW4.SuperUltrawide-<versión>.zip` de la
   [última versión](https://github.com/JGreywarden/dow4-ultrawide-fix/releases/latest) y cierra el
   juego si lo tienes abierto.
2. **Abre la carpeta del juego**: en Steam, clic derecho en el juego → **Administrar** →
   **Ver archivos locales**.
3. **Entra en la carpeta `DawnOfWar4`** que hay dentro: la que contiene `DawnOfWar4.exe`. Todo va
   ahí, no en la carpeta de fuera.
4. **Copia ahí todo el contenido del zip.** Al terminar debe quedar así:

   ```
   DawnOfWar4\
   ├── DawnOfWar4.exe                  ← del juego, ya estaba
   ├── winhttp.dll                     ← del zip
   ├── doorstop_config.ini             ← del zip
   ├── .doorstop_version               ← del zip
   ├── DoW4.SuperUltrawide-LEEME.txt   ← del zip (estas mismas instrucciones)
   ├── dotnet\                         ← del zip
   └── BepInEx\                        ← del zip
   ```

5. **Arranca el juego** desde Steam, como siempre.

> [!WARNING]
> **«Extraer todo» de Windows crea una carpeta nueva** con el nombre del zip, y así el mod no
> carga. Abre el zip, selecciona todo su contenido y arrástralo a la carpeta, o usa «Extraer aquí»
> de 7-Zip o WinRAR. La comprobación es sencilla: `winhttp.dll` tiene que estar justo al lado de
> `DawnOfWar4.exe`.

### El primer arranque

> [!IMPORTANT]
> **El primer arranque tarda un par de minutos** en mostrar el juego: el cargador lo está
> preparando. Es normal, no lo cierres.

- **Necesita internet**: el cargador descarga unas bibliotecas de Unity.
- **Puede abrirse una ventana negra con texto.** Es la consola del cargador; si la cierras, se
  cierra el juego. Se puede ocultar poniendo `Enabled = false` en la sección `[Logging.Console]` de
  `BepInEx\config\BepInEx.cfg`.
- **Puede que el juego se cierre solo al llegar al menú.** Vuelve a abrirlo y ya irá normal.
- Todo esto se repite la primera vez que arrancas **después de cada actualización del juego**.

### Cómo saber si funciona

En una pantalla 32:9, los botones del menú principal aparecen agrupados en el centro en vez de
pegados a los bordes. Además, tras arrancar existe `BepInEx\LogOutput.log`, con una línea como
`DoW4 Super Ultrawide 1.0.0; build del juego: …`.

### Actualizar el mod

Copia el contenido del zip nuevo encima del anterior y acepta reemplazar los archivos. Tu
configuración (`DoW4.SuperUltrawide.cfg`) se conserva.

## Configuración

Tras el primer arranque aparece `DawnOfWar4\BepInEx\config\DoW4.SuperUltrawide.cfg`. Se edita con
el Bloc de notas y los cambios se aplican al volver a abrir el juego.

| Sección | Clave | Por defecto | Qué controla |
|---|---|---|---|
| `[Interface]` | `TargetAspect` | `21:9` | Aspecto del área centrada y de las cámaras: una proporción (`21:9`, `16:9`, `3440:1440`) o un número (`2.37`) |
| `[Hud]` | `Enabled` | `true` | HUD de partida centrado |
| `[Menus]` | `Enabled` | `true` | Menús centrados |
| `[ArmyPainter]` | `Enabled` | `true` | Interfaz del pintor de ejércitos centrada |
| `[LoadingScreens]` | `Enabled` | `true` | Pantallas de carga: texto y barra centrados, ilustración entera y fondo difuminado |
| `[CampaignMap]` | `Enabled` | `true` | Paneles del mapa de campaña centrados |
| `[Cinematics]` | `Enabled` | `true` | Vídeos completos, con barras a los lados |
| `[ArmyPainterCamera]` | `Enabled` | `true` | Hor+ en la cámara de la unidad del pintor |
| `[WorldMapCamera]` | `Enabled` | `true` | Hor+ en la cámara del fondo del menú principal y del mapa de campaña |

Con un `TargetAspect` inválido, la interfaz y las cámaras se quedan como en el juego original.

## Compatibilidad

- **Multijugador: bajo tu responsabilidad.** El mod es solo visual, funciona únicamente en tu
  equipo y no distingue entre modos de juego, pero no existe una política oficial sobre mods en
  partidas en línea. Si prefieres no arriesgar, desactívalo antes de jugar en línea (mira
  [Desinstalación](#desinstalación)).
- **Incompatible con "Centered Main Menu and Hud".** Los dos mueven los mismos elementos; usa solo uno.
- **Otros mods de ultrapanorámico.** No se ha probado junto a ninguno. Evita combinar mods que
  toquen la interfaz, los vídeos o las cámaras.
- **Si ya usas BepInEx con este juego.** Debería bastar con copiar la carpeta
  `BepInEx\plugins\DoW4.SuperUltrawide` del zip a tu instalación, aunque esa combinación no se ha probado.
- **Linux y Steam Deck.** Sin probar.

## Limitaciones conocidas

- El **mapa de campaña** todavía no se ha podido ver en el juego: sus paneles se centran siguiendo
  el mismo criterio que el resto, sin comprobación visual.
- Tampoco se han podido comprobar tres pantallas que piden otro jugador o terminar una partida
  concreta (*Last Stand*, sus resultados y la sala cooperativa).
- En las pantallas de carga, el cuadro de texto pisa unos píxeles el borde izquierdo de la ilustración.
- Si algún vídeo lleva rótulos superpuestos, no se ha comprobado dónde quedan con las barras laterales.

## Solución de problemas

- **El juego se cierra en el primer arranque.** Es normal; ábrelo otra vez.
- **Me molesta la ventana negra con texto.** Es la consola del cargador. Se oculta poniendo
  `Enabled = false` en la sección `[Logging.Console]` de `BepInEx\config\BepInEx.cfg`.
- **Tras una actualización del juego algo se ve como antes.** Mira si hay una versión nueva del mod.
  Mientras tanto el juego funciona: el arreglo afectado se desactiva solo.
- **No noto ningún cambio.** Comprueba que `winhttp.dll` está junto a `DawnOfWar4.exe` y que existe
  `BepInEx\LogOutput.log` después de arrancar.
- **Quiero informar de un fallo.** Abre una
  [incidencia](https://github.com/JGreywarden/dow4-ultrawide-fix/issues) con una captura, tu
  resolución y el archivo `DawnOfWar4\BepInEx\LogOutput.log`.

## Desinstalación

Borra de la carpeta que contiene `DawnOfWar4.exe`:

- los archivos `winhttp.dll`, `doorstop_config.ini`, `.doorstop_version` y `DoW4.SuperUltrawide-LEEME.txt`
- las carpetas `dotnet` y `BepInEx`

Para desactivarlo solo un rato, basta con cambiar el nombre de `winhttp.dll` (por ejemplo, a
`winhttp.dll.off`) y devolvérselo después. El mod no modifica ningún archivo del juego, así que no
hace falta verificar la instalación en Steam.

## Compilar desde el código

Hace falta el [SDK de .NET 10](https://dotnet.microsoft.com/download), `git` y el juego instalado.
El repositorio está pensado para clonarse en la carpeta de instalación del juego.

```powershell
.\tools\Install-Loader.ps1          # monta el cargador en la carpeta del juego
# arranca el juego una vez para que el cargador genere sus ensamblados
dotnet build                        # compila y copia el plugin a BepInEx\plugins
dotnet test                         # tests de la lógica (Core)
.\tools\New-Release.ps1             # genera el zip de publicación en dist\
```

La lógica (aspectos, Hor+, colocación) vive en `Core`, sin dependencias y con tests; `Plugin` solo
lee el estado del juego y aplica el resultado. [CLAUDE.md](CLAUDE.md) recoge la arquitectura y lo
que se sabe del juego.

## Licencia y créditos

- El mod se publica bajo la [licencia MIT](LICENSE).
- El zip incluye [BepInEx](https://github.com/BepInEx/BepInEx) y sus dependencias, cada una con su
  licencia: están detalladas en [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).
- `LibCpp2IL` va recompilado con un único cambio, necesario para que el cargador acepte este juego;
  [tools/Install-Loader.ps1](tools/Install-Loader.ps1) lo reproduce desde el código oficial.

## Aviso legal

Proyecto no oficial hecho por fans, sin afiliación ni respaldo de los desarrolladores, los editores
ni los titulares de la licencia de *Warhammer 40,000*. Todas las marcas pertenecen a sus dueños.
Este repositorio y sus descargas no contienen archivos del juego.
