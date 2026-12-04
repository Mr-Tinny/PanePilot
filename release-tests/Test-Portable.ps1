param(
    [Parameter(Mandatory)][string] $Archive,
    [Parameter(Mandatory)][version] $Version,
    [string] $FailureScreenshot = "PanePilot-$Version-fullscreen-failure-$([guid]::NewGuid().ToString('N')).png",
    [switch] $TestBackgroundHover
)
$ErrorActionPreference = 'Stop'
$zip = Get-Item -LiteralPath $Archive
$scratch = Join-Path $PWD.ProviderPath ('PanePilot-visual-' + [guid]::NewGuid().ToString('N'))
try {
    Expand-Archive -LiteralPath $zip.FullName -DestinationPath $scratch
    $app = Join-Path $scratch 'PanePilot'
    $exe = Join-Path $app 'PanePilot.exe'
    $binaryVersion = [Reflection.AssemblyName]::GetAssemblyName($exe).Version
    if ($binaryVersion -ne $Version) { throw "Expected $Version but the ZIP contains $binaryVersion" }

    $compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
    $testExe = Join-Path $app 'CaptionPaintTest.exe'
    $core = Join-Path $app 'Microsoft.Web.WebView2.Core.dll'
    $forms = Join-Path $app 'Microsoft.Web.WebView2.WinForms.dll'
    & $compiler /nologo /target:exe /platform:x64 /optimize+ /codepage:65001 "/r:$core" "/r:$forms" "/out:$testExe" `
        (Join-Path $PSScriptRoot 'CaptionTestHost.cs') (Join-Path $PSScriptRoot 'CaptionPaintTest.cs') (Join-Path $PSScriptRoot 'BackgroundHoverTest.cs')
    if ($LASTEXITCODE -ne 0) { throw 'Could not compile the Windows visual test' }

    $screenshot = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($FailureScreenshot)
    $options = @()
    if ($TestBackgroundHover) { $options += '--test-background-hover' }
    & $testExe (Join-Path $scratch 'profile') (Join-Path $PSScriptRoot 'fixtures') $screenshot @options
    if ($LASTEXITCODE -ne 0) { throw "Two-pane visual test failed for $Version" }
} finally {
    # Only remove this run's direct child of the working directory.
    $resolved = Resolve-Path -LiteralPath $scratch -ErrorAction SilentlyContinue
    if ($resolved -and
        [IO.Path]::GetDirectoryName($resolved.ProviderPath) -eq $PWD.ProviderPath -and
        [IO.Path]::GetFileName($resolved.ProviderPath) -match '^PanePilot-visual-[0-9a-f]{32}$') {
        Remove-Item -LiteralPath $resolved.ProviderPath -Recurse -Force -ErrorAction SilentlyContinue
    }
}
