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
        (Join-Path $PSScriptRoot 'CaptionTestHost.cs') (Join-Path $PSScriptRoot 'CaptionPaintTest.cs') (Join-Path $PSScriptRoot 'BackgroundHoverTest.cs') (Join-Path $PSScriptRoot 'AudioTest.cs') (Join-Path $PSScriptRoot 'PlaybackTest.cs') (Join-Path $PSScriptRoot 'RemoteTest.cs') (Join-Path $PSScriptRoot 'ControlsTest.cs')
    if ($LASTEXITCODE -ne 0) { throw 'Could not compile the Windows visual test' }

    $screenshot = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($FailureScreenshot)
    $options = @()
    if ($TestBackgroundHover) { $options += '--test-background-hover' }
    & $testExe (Join-Path $scratch 'profile') (Join-Path $PSScriptRoot 'fixtures') $screenshot @options
    if ($LASTEXITCODE -ne 0) { throw "Two-pane visual test failed for $Version" }
    if ($Version -ge [version]'1.0.0.45') {
        & $testExe (Join-Path $scratch 'playback-profile') (Join-Path $PSScriptRoot 'fixtures') $screenshot --playback
        if ($LASTEXITCODE -ne 0) { throw "Playback settings test failed for $Version" }
    }
    if ($Version -ge [version]'1.0.0.46') {
        & $testExe (Join-Path $scratch 'remote-profile') (Join-Path $PSScriptRoot 'fixtures') $screenshot --remote
        if ($LASTEXITCODE -ne 0) { throw "Phone remote and gesture tests failed for $Version" }
    }
    if ($Version -ge [version]'1.0.0.47') {
        & $testExe (Join-Path $scratch 'controls-profile') (Join-Path $PSScriptRoot 'fixtures') $screenshot --controls
        if ($LASTEXITCODE -ne 0) { throw "Extended controls tests failed for $Version" }
    }
    if ($Version -ge [version]'1.0.0.44') {
        $geometry = Join-Path $app 'StackPictureTest.exe'
        & $compiler /nologo /target:exe /platform:x64 /optimize+ /codepage:65001 "/r:$core" "/r:$forms" "/out:$geometry" (Join-Path $PSScriptRoot 'StackPictureTest.cs')
        if ($LASTEXITCODE -ne 0) { throw 'Could not compile the pane layout test' }
        & $geometry (Join-Path $scratch 'layout-profile') (Join-Path $PSScriptRoot 'fixtures')
        if ($LASTEXITCODE -ne 0) { throw "Fullscreen pane layout failed for $Version" }
    }
    if ($Version -ge [version]'1.0.0.43') {
        $profile = Join-Path $scratch 'audio-profile'
        foreach ($state in @('on','off','again','legacy')) {
            if ($state -eq 'legacy') {
                $profile = Join-Path $scratch 'legacy-enabled'
                New-Item -ItemType Directory -Path $profile | Out-Null
                New-Item -ItemType File -Path (Join-Path $profile 'window-share-audio.enabled') | Out-Null
            }
            & $testExe $profile (Join-Path $PSScriptRoot 'fixtures') $screenshot --test-audio $state
            if ($LASTEXITCODE -ne 0) { throw "Discord audio preference failed for $state on $Version" }
        }
    }
    if ($Version -ge [version]'1.0.0.69') {
        $probe = Join-Path $app 'Verify-AutoSwitch.exe'
        & $compiler /nologo /target:exe /platform:x64 /r:System.Drawing.dll "/out:$probe" (Join-Path $PSScriptRoot 'Verify-AutoSwitch.cs')
        if ($LASTEXITCODE) { throw 'Auto Switch verification failed to compile' }
        & $probe
        if ($LASTEXITCODE) { throw 'Auto Switch runtime verification failed' }
    }
} finally {
    # Only remove this run's direct child of the working directory.
    $resolved = Resolve-Path -LiteralPath $scratch -ErrorAction SilentlyContinue
    if ($resolved -and
        [IO.Path]::GetDirectoryName($resolved.ProviderPath) -eq $PWD.ProviderPath -and
        [IO.Path]::GetFileName($resolved.ProviderPath) -match '^PanePilot-visual-[0-9a-f]{32}$') {
        Remove-Item -LiteralPath $resolved.ProviderPath -Recurse -Force -ErrorAction SilentlyContinue
    }
}
