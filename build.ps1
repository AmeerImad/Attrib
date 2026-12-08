param(
    [ValidateSet("Debug", "Release")]
    [string]$Configuration = "Release",
    [switch]$UseInstalledFramework
)
$ErrorActionPreference = "Stop"
$msbuild = Join-Path $env:WINDIR "Microsoft.NET\Framework\v4.0.30319\MSBuild.exe"
if (!(Test-Path -LiteralPath $msbuild)) { throw "Required .NET Framework build tools are not installed." }
$buildArgs = @((Join-Path $PSScriptRoot "Attrib.sln"), "/t:Rebuild", "/p:Configuration=$Configuration", "/verbosity:minimal", "/nologo")
if ($UseInstalledFramework) {
    $framework = Join-Path $env:WINDIR "Microsoft.NET\Framework\v4.0.30319"
    $buildArgs += "/p:FrameworkPathOverride=$framework"
}
& $msbuild @buildArgs
if ($LASTEXITCODE -ne 0) { throw "Build failed with exit code $LASTEXITCODE." }
