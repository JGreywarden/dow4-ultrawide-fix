#requires -Version 5.1
<#
.SYNOPSIS
    monta el cargador del mod: bepinex oficial con libcpp2il recompilado.
.DESCRIPTION
    el bepinex estándar no arranca con dawn of war iv por dos motivos, y este script corrige ambos:
    - cpp2il rechaza el juego porque su número de métodos genéricos supera un límite de cordura;
      se recompila libcpp2il desde su código oficial con ese límite ampliado.
    - reenviar el log de unity tira el juego al arrancar; se desactiva en la configuración.
    necesita git, el sdk de .net e internet. no toca ningún archivo del juego.
.PARAMETER GameDir
    carpeta que contiene DawnOfWar4.exe.
.PARAMETER Force
    reinstala encima de un bepinex existente (conserva plugins y configuración).
#>
param(
    [string]$GameDir = (Join-Path $PSScriptRoot '..\DawnOfWar4'),
    [switch]$Force
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

# versiones fijadas: cpp2il debe ser el commit exacto con el que se compiló este bepinex
$BepInExUrl = 'https://builds.bepinex.dev/projects/bepinex_be/793/BepInEx-Unity.IL2CPP-win-x64-6.0.0-be.793%2Bdbc82f0.zip'
$BepInExSha256 = '5b63d7d0e92a2448ccd13b738ff95ff1cc1026c6d718555d4df8e6c824953ac4'
$Cpp2IlRepo = 'https://github.com/SamboyCoding/Cpp2IL.git'
$Cpp2IlCommit = '558ddd98642010897d54316b51fbaa7889fda093'
$Cpp2IlFramework = 'net6.0'

# el juego ronda las 870 000 entradas (0xD4000); el límite de serie se queda corto
$PatchedFile = 'LibCpp2IL/BinarySearcher.cs'
$StockCheck = 'ok = mrWords[i] < 0xC_0000;'
$RaisedCheck = 'ok = mrWords[i] < 0x40_0000;'

$GameExe = 'DawnOfWar4.exe'
$ConfigPath = 'BepInEx\config\BepInEx.cfg'
$LogListeningOff = 'UnityLogListening = false'

function Invoke-Native {
    # los ejecutables nativos no lanzan excepción al fallar: hay que mirar su código de salida.
    # su salida va a la consola para que no se cuele en el valor devuelto por quien llama.
    param([string]$Command, [string[]]$Arguments)
    & $Command @Arguments | Out-Host
    if ($LASTEXITCODE -ne 0) { throw "$Command $($Arguments -join ' ') terminó con código $LASTEXITCODE" }
}

function Get-BepInEx {
    param([string]$WorkDir)
    $zip = Join-Path $WorkDir 'bepinex.zip'
    Invoke-WebRequest -Uri $BepInExUrl -OutFile $zip -UseBasicParsing
    $hash = (Get-FileHash $zip -Algorithm SHA256).Hash
    if ($hash -ne $BepInExSha256) { throw "el zip de bepinex no coincide con el hash esperado: $hash" }
    $target = Join-Path $WorkDir 'bepinex'
    Expand-Archive -Path $zip -DestinationPath $target
    return $target
}

function Get-Cpp2IlSource {
    param([string]$WorkDir)
    $source = Join-Path $WorkDir 'cpp2il'
    Invoke-Native git @('init', '--quiet', $source)
    Invoke-Native git @('-C', $source, 'fetch', '--quiet', '--depth', '1', $Cpp2IlRepo, $Cpp2IlCommit)
    Invoke-Native git @('-C', $source, '-c', 'advice.detachedHead=false', 'checkout', '--quiet', 'FETCH_HEAD')
    # su global.json exige el sdk 9 y no deja compilar con uno más nuevo
    Remove-Item (Join-Path $source 'global.json')
    return $source
}

function Set-RaisedLimit {
    param([string]$Source)
    $file = Join-Path $Source $PatchedFile
    $code = [IO.File]::ReadAllText($file)
    if (-not $code.Contains($StockCheck)) { throw "no se encuentra el límite a ampliar en $PatchedFile" }
    [IO.File]::WriteAllText($file, $code.Replace($StockCheck, $RaisedCheck))
}

function Build-LibCpp2Il {
    param([string]$Source)
    $project = Join-Path $Source 'LibCpp2IL/LibCpp2IL.csproj'
    $arguments = @('build', $project, '-c', 'Release', '-f', $Cpp2IlFramework,
        '-p:GeneratePackageOnBuild=false', '-nologo', '-v', 'quiet', '-clp:ErrorsOnly')
    Invoke-Native dotnet $arguments
    return Join-Path $Source "LibCpp2IL/bin/Release/$Cpp2IlFramework/LibCpp2IL.dll"
}

function Set-LogListeningOff {
    param([string]$GameDir)
    $config = Join-Path $GameDir $ConfigPath
    if (-not (Test-Path $config)) {
        New-Item -ItemType Directory -Force (Split-Path $config) | Out-Null
        Set-Content $config "[Logging]`r`n`r`n$LogListeningOff" -Encoding ascii
        return
    }
    $text = (Get-Content $config -Raw) -replace 'UnityLogListening\s*=\s*true', $LogListeningOff
    Set-Content $config $text -Encoding ascii -NoNewline
}

function Install-Loader {
    param([string]$BepInEx, [string]$LibCpp2Il, [string]$GameDir)
    Copy-Item (Join-Path $BepInEx '*') $GameDir -Recurse -Force
    Copy-Item $LibCpp2Il (Join-Path $GameDir 'BepInEx\core\LibCpp2IL.dll') -Force
    Set-LogListeningOff $GameDir
}

if (-not (Test-Path (Join-Path $GameDir $GameExe))) { throw "no se encuentra $GameExe en $GameDir" }
$GameDir = (Resolve-Path $GameDir).Path
if ((Test-Path (Join-Path $GameDir 'BepInEx')) -and -not $Force) {
    throw "ya hay un bepinex en $GameDir; usa -Force para reinstalar encima"
}

$workDir = Join-Path ([IO.Path]::GetTempPath()) "dow4-loader-$([Guid]::NewGuid().ToString('N'))"
New-Item -ItemType Directory $workDir | Out-Null
try {
    $bepInEx = Get-BepInEx $workDir
    $source = Get-Cpp2IlSource $workDir
    Set-RaisedLimit $source
    $libCpp2Il = Build-LibCpp2Il $source
    Install-Loader $bepInEx $libCpp2Il $GameDir
    Write-Host "cargador instalado en $GameDir. el primer arranque del juego tarda unos minutos."
}
finally {
    Remove-Item $workDir -Recurse -Force -ErrorAction SilentlyContinue
}
