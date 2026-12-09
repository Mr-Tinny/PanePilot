param([string]$App)
$ErrorActionPreference='Stop'
$App=(Resolve-Path -LiteralPath $App).ProviderPath
$test=(Resolve-Path 'release-tests').ProviderPath
$hostPath=Join-Path $env:RUNNER_TEMP 'PanePilot-audio-test-host.cs'
[IO.File]::WriteAllText($hostPath,(Get-Content "$test\CaptionTestHost.cs" -Raw).Replace('await TestCaptionPaint();','await CheckAudioSetting(args[4]);'))
$hostExe="$App\AudioTest.exe"
& "$env:WINDIR\Microsoft.NET/Framework64/v4.0.30319/csc.exe" /nologo /target:exe /platform:x64 /codepage:65001 "/out:$hostExe" "/r:$App\Microsoft.Web.WebView2.Core.dll" "/r:$App\Microsoft.Web.WebView2.WinForms.dll" $hostPath "$test\CaptionPaintTest.cs" "$test\BackgroundHoverTest.cs" "$PSScriptRoot\AudioTest.cs"
if($LASTEXITCODE){throw "Compilation failed"}
$profile="$env:RUNNER_TEMP\audio-check"
foreach($mode in @('on','off','again')){
 & $hostExe $profile "$test\fixtures" "$env:RUNNER_TEMP\diagnostic.png" --audio $mode
 if($LASTEXITCODE){throw "Failed $mode"}
}
$legacy="$env:RUNNER_TEMP\audio-legacy"
New-Item -ItemType Directory $legacy | Out-Null
New-Item -ItemType File "$legacy/window-share-audio.enabled" | Out-Null
& $hostExe $legacy "$test\fixtures" "$env:RUNNER_TEMP\diagnostic.png" --audio legacy
if($LASTEXITCODE){throw "Legacy setting failed"}
Remove-Item $hostExe
