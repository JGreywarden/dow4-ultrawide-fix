#requires -Version 5.1
<#
.SYNOPSIS
    genera el zip de publicación: el cargador, el mod y las licencias de terceros.
.DESCRIPTION
    el zip se extrae junto a DawnOfWar4.exe. el cargador se copia de la instalación local, que debe
    haberse montado con tools\Install-Loader.ps1; no entra nada del juego ni generado a partir de él.
    necesita el sdk de .net e internet (descarga el texto de cada licencia) y el juego cerrado,
    porque compilar copia el plugin a su carpeta.
.PARAMETER GameDir
    carpeta que contiene DawnOfWar4.exe y el cargador ya instalado.
.PARAMETER OutDir
    carpeta en la que se deja el zip.
#>
param(
    [string]$GameDir = (Join-Path $PSScriptRoot '..\DawnOfWar4'),
    [string]$OutDir = (Join-Path $PSScriptRoot '..\dist')
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$ModName = 'DoW4.SuperUltrawide'
$RepoDir = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$VersionFile = 'Directory.Build.props'
$PluginProject = "src\$ModName.Plugin"
$PluginOutput = "$PluginProject\bin\Release\net6.0"
$PluginFiles = @("$ModName.Plugin.dll", "$ModName.Core.dll")
$ModDir = "BepInEx\plugins\$ModName"
$Documents = @('README.md', 'LICENSE', 'THIRD-PARTY-NOTICES.md')

# instrucciones en texto plano, a la vista en la raíz del zip para quien no pase por el readme
$Instructions = 'tools\release\LEEME.txt'
$InstructionsName = "$ModName-LEEME.txt"

# la sonda de diagnóstico vuelca el montaje del juego en el log: nunca debe publicarse
$ProbeDir = "$PluginProject\Diagnostics"

# lo que forma el cargador. interop, unity-libs y cache salen del juego y no se distribuyen:
# el cargador los vuelve a generar en el primer arranque de cada jugador
$LoaderItems = @('winhttp.dll', 'doorstop_config.ini', '.doorstop_version', 'dotnet', 'BepInEx\core')

# la misma configuración mínima que deja Install-Loader.ps1: reenviar el log de unity tira el juego
$LoaderConfig = 'BepInEx\config\BepInEx.cfg'
$LoaderConfigText = "[Logging]`r`n`r`nUnityLogListening = false"

# texto de la licencia de cada componente del cargador, tal como lo publica su autor
$Licenses = [ordered]@{
    'BepInEx.txt'                = 'https://raw.githubusercontent.com/BepInEx/BepInEx/master/LICENSE'
    'UnityDoorstop.txt'          = 'https://raw.githubusercontent.com/NeighTools/UnityDoorstop/master/LICENSE'
    'Il2CppInterop.txt'          = 'https://raw.githubusercontent.com/BepInEx/Il2CppInterop/master/LICENSE'
    'GPL-3.0.txt'                = 'https://www.gnu.org/licenses/gpl-3.0.txt'
    'Cpp2IL.txt'                 = 'https://raw.githubusercontent.com/SamboyCoding/Cpp2IL/558ddd98642010897d54316b51fbaa7889fda093/LICENSE'
    'HarmonyX.txt'               = 'https://raw.githubusercontent.com/BepInEx/HarmonyX/master/LICENSE'
    'MonoMod.txt'                = 'https://raw.githubusercontent.com/MonoMod/MonoMod/reorganize/LICENSE'
    'Mono.Cecil.txt'             = 'https://raw.githubusercontent.com/jbevain/cecil/master/LICENSE.txt'
    'AsmResolver.txt'            = 'https://raw.githubusercontent.com/Washi1337/AsmResolver/master/LICENSE.md'
    'Iced.txt'                   = 'https://raw.githubusercontent.com/icedland/iced/master/LICENSE.txt'
    'Disarm.txt'                 = 'https://raw.githubusercontent.com/SamboyCoding/Disarm/master/LICENSE'
    'Capstone.NET.txt'           = 'https://raw.githubusercontent.com/9ee1/Capstone.NET/master/LICENSE'
    'Capstone.txt'               = 'https://raw.githubusercontent.com/capstone-engine/capstone/next/LICENSES/LICENSE.TXT'
    'AssetRipper.CIL.txt'        = 'https://raw.githubusercontent.com/AssetRipper/AssetRipper.CIL/main/LICENSE'
    'AssetRipper.Primitives.txt' = 'https://raw.githubusercontent.com/AssetRipper/AssetRipper.Primitives/master/License.md'
    'SemanticVersioning.txt'     = 'https://raw.githubusercontent.com/adamreeve/semver.net/master/LICENSE'
    'Dobby.txt'                  = 'https://raw.githubusercontent.com/jmpews/Dobby/master/LICENSE'
    'dotnet-runtime.txt'         = 'https://raw.githubusercontent.com/dotnet/runtime/main/LICENSE.TXT'
    'dotnet-runtime-terceros.txt' = 'https://raw.githubusercontent.com/dotnet/runtime/main/THIRD-PARTY-NOTICES.TXT'
}

function Get-ModVersion {
    $text = Get-Content (Join-Path $RepoDir $VersionFile) -Raw
    if ($text -notmatch '<Version>([^<]+)</Version>') { throw "no se encuentra la versión en $VersionFile" }
    return $Matches[1]
}

function Build-Plugin {
    # los ejecutables nativos no lanzan excepción al fallar: hay que mirar su código de salida
    & dotnet build (Join-Path $RepoDir $PluginProject) -c Release -nologo -v quiet -clp:ErrorsOnly | Out-Host
    if ($LASTEXITCODE -ne 0) { throw "la compilación terminó con código $LASTEXITCODE (¿está el juego abierto?)" }
}

function Copy-Into {
    # copia un archivo o una carpeta entera conservando su ruta relativa
    param([string]$From, [string]$To, [string]$Item)
    $source = Join-Path $From $Item
    if (-not (Test-Path $source)) { throw "falta $source" }
    $target = Join-Path $To $Item
    New-Item -ItemType Directory -Force (Split-Path $target) | Out-Null
    Copy-Item $source $target -Recurse -Force
}

function Copy-Loader {
    param([string]$Stage)
    foreach ($item in $LoaderItems) { Copy-Into $GameDir $Stage $item }
    $config = Join-Path $Stage $LoaderConfig
    New-Item -ItemType Directory -Force (Split-Path $config) | Out-Null
    Set-Content $config $LoaderConfigText -Encoding ascii
}

function Copy-Mod {
    param([string]$Stage)
    $modDir = Join-Path $Stage $ModDir
    New-Item -ItemType Directory -Force $modDir | Out-Null
    foreach ($file in $PluginFiles) { Copy-Item (Join-Path $RepoDir "$PluginOutput\$file") $modDir }
    foreach ($document in $Documents) { Copy-Item (Join-Path $RepoDir $document) $modDir }
    Copy-Item (Join-Path $RepoDir $Instructions) (Join-Path $Stage $InstructionsName)
    return $modDir
}

function Save-Licenses {
    param([string]$ModDir)
    $target = Join-Path $ModDir 'licenses'
    New-Item -ItemType Directory -Force $target | Out-Null
    foreach ($name in $Licenses.Keys) {
        Invoke-WebRequest -Uri $Licenses[$name] -OutFile (Join-Path $target $name) -UseBasicParsing
    }
}

function New-Zip {
    param([string]$Stage, [string]$Version)
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    New-Item -ItemType Directory -Force $OutDir | Out-Null
    $zip = Join-Path (Resolve-Path $OutDir).Path "$ModName-$Version.zip"
    Remove-Item $zip -ErrorAction SilentlyContinue
    [IO.Compression.ZipFile]::CreateFromDirectory($Stage, $zip)
    return $zip
}

if (Test-Path (Join-Path $RepoDir $ProbeDir)) { throw "la sonda sigue en $ProbeDir; quítala antes de publicar" }
$GameDir = (Resolve-Path $GameDir).Path
$version = Get-ModVersion

$stage = Join-Path ([IO.Path]::GetTempPath()) "dow4-release-$([Guid]::NewGuid().ToString('N'))"
New-Item -ItemType Directory $stage | Out-Null
try {
    Build-Plugin
    Copy-Loader $stage
    Save-Licenses (Copy-Mod $stage)
    $zip = New-Zip $stage $version
    $megabytes = [Math]::Round((Get-Item $zip).Length / 1MB, 1)
    Write-Host "zip de la versión $version en $zip ($megabytes MB)"
    Write-Host "sha256: $((Get-FileHash $zip -Algorithm SHA256).Hash)"
}
finally {
    Remove-Item $stage -Recurse -Force -ErrorAction SilentlyContinue
}
