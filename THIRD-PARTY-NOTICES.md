# Avisos de terceros

El zip de publicación de DoW4 Super Ultrawide incluye, además del mod (licencia MIT, archivo
`LICENSE`), el cargador que necesita para funcionar. Ese cargador es obra de otros autores y cada
componente conserva su propia licencia. El texto completo de cada una va en la carpeta `licenses`
del zip.

Este documento no forma parte de ninguna de esas licencias; solo indica qué se distribuye, de dónde
sale y en qué condiciones.

## Componentes incluidos

| Componente | Versión | Licencia | Código fuente |
|---|---|---|---|
| BepInEx | 6.0.0-be.793 (`dbc82f0`) | LGPL-2.1 | https://github.com/BepInEx/BepInEx |
| UnityDoorstop (`winhttp.dll`) | 4.6.0 | LGPL-2.1 | https://github.com/NeighTools/UnityDoorstop |
| Il2CppInterop | 1.5.3 (`dbda1cb`) | LGPL-3.0 | https://github.com/BepInEx/Il2CppInterop |
| Cpp2IL, LibCpp2IL, StableNameDotNet y WasmDisassembler | `558ddd9` | MIT | https://github.com/SamboyCoding/Cpp2IL |
| HarmonyX (`0Harmony.dll`) | 2.10.2 | MIT | https://github.com/BepInEx/HarmonyX |
| MonoMod | 22.07.31.01 | MIT | https://github.com/MonoMod/MonoMod |
| Mono.Cecil | 0.11.4 | MIT | https://github.com/jbevain/cecil |
| AsmResolver | 6.0.0-beta.5 | MIT | https://github.com/Washi1337/AsmResolver |
| Iced | 1.21.0 | MIT | https://github.com/icedland/iced |
| Disarm | `8574010` | MIT | https://github.com/SamboyCoding/Disarm |
| Capstone.NET | 2.3.2 | MIT | https://github.com/9ee1/Capstone.NET |
| Capstone | la incluida en Capstone.NET | BSD-3-Clause | https://github.com/capstone-engine/capstone |
| AssetRipper.CIL | 1.2.2 | MIT | https://github.com/AssetRipper/AssetRipper.CIL |
| AssetRipper.Primitives | 3.2.0 | MIT | https://github.com/AssetRipper/AssetRipper.Primitives |
| SemanticVersioning | 2.0.2 | MIT | https://github.com/adamreeve/semver.net |
| Dobby (`dobby.dll`) | la incluida en BepInEx | Apache-2.0 | https://github.com/jmpews/Dobby |
| .NET Runtime (carpeta `dotnet`) | la incluida en BepInEx | MIT | https://github.com/dotnet/runtime |

Todos los binarios proceden del paquete oficial
`BepInEx-Unity.IL2CPP-win-x64-6.0.0-be.793+dbc82f0.zip` de https://builds.bepinex.dev, sin
modificar, con una única excepción.

## Componente modificado: LibCpp2IL

`BepInEx\core\LibCpp2IL.dll` está recompilado desde el código oficial de Cpp2IL (commit
`558ddd98642010897d54316b51fbaa7889fda093`) con un solo cambio en `LibCpp2IL/BinarySearcher.cs`: el
límite de cordura sobre el número de métodos genéricos pasa de `0xC_0000` a `0x40_0000`, porque
*Dawn of War IV* lo supera y el cargador original se niega a arrancar.

El script [tools/Install-Loader.ps1](https://github.com/JGreywarden/dow4-ultrawide-fix/blob/main/tools/Install-Loader.ps1)
del repositorio descarga ese código, aplica el cambio y lo compila, de modo que cualquiera puede
reproducirlo.

## Componentes bajo LGPL

BepInEx, UnityDoorstop e Il2CppInterop se distribuyen sin modificar, como bibliotecas separadas que
puedes sustituir por otras versiones. Su código fuente está en los enlaces de la tabla, en las
versiones indicadas. El mod los usa pero no los incorpora: sus dos archivos
(`DoW4.SuperUltrawide.Plugin.dll` y `DoW4.SuperUltrawide.Core.dll`) son obra independiente.
