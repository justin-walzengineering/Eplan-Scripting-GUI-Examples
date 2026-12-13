<#
  Copies every example script into a staging folder and prepends the namespaces that
  Eplan adds when it compiles a script, so name clashes (for example
  EventHandler) show up here instead of inside Eplan.

  The extra usings go on the SAME first line as the file's first line, so line numbers in
  error messages still match the real file. Duplicate usings only produce warning CS0105,
  which the project ignores, just as Eplan does.

  Called by CompileCheck.csproj. Not meant to be run by hand.
#>
param(
    [Parameter(Mandatory = $true)][string]$Source,
    [Parameter(Mandatory = $true)][string]$Destination
)

# The seven namespaces Eplan's script compiler adds to every script, confirmed in
# Eplan 2026 and 2027 (see docs/how-eplan-loads-scripts.md). Gui is NOT added: a script
# that uses it needs its own "using Eplan.EplApi.Gui;" line.
$injected = 'using System; using System.Linq; using System.Windows.Forms; using Eplan.EplApi.ApplicationFramework; using Eplan.EplApi.Base; using Eplan.EplApi.MasterData; using Eplan.EplApi.Scripting; '

if (Test-Path $Destination) { Remove-Item $Destination -Recurse -Force }
New-Item -ItemType Directory -Force $Destination | Out-Null

$sourceRoot = (Resolve-Path $Source).Path.TrimEnd('\')
Get-ChildItem $sourceRoot -Recurse -Filter *.cs | ForEach-Object {
    $relative = $_.FullName.Substring($sourceRoot.Length).TrimStart('\')
    $target = Join-Path $Destination $relative
    New-Item -ItemType Directory -Force (Split-Path $target) | Out-Null

    $text = [IO.File]::ReadAllText($_.FullName)
    [IO.File]::WriteAllText($target, $injected + $text, (New-Object Text.UTF8Encoding($false)))
}
