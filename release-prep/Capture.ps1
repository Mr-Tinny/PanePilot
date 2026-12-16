param([string]$App, [string]$Out)
$ErrorActionPreference='Stop'
$App=(Resolve-Path -LiteralPath $App).ProviderPath
$test=(Resolve-Path 'release-tests').ProviderPath
$hostSource=(Get-Content "$test\CaptionTestHost.cs" -Raw).Replace('await TestCaptionPaint();','await CaptureExample(args[4], args[2]);')
$hostPath=Join-Path $env:RUNNER_TEMP 'PanePilot-capture-host.cs'
[IO.File]::WriteAllText($hostPath,$hostSource)
$csc="$env:WINDIR\Microsoft.NET/Framework64/v4.0.30319/csc.exe"
$hostExe="$App\WindowsCapture.exe"
& $csc "/win32icon:$PSScriptRoot\PanePilot.ico" /nologo /target:exe /platform:x64 /codepage:65001 "/out:$hostExe" "/r:$App\Microsoft.Web.WebView2.Core.dll" "/r:$App\Microsoft.Web.WebView2.WinForms.dll" $hostPath "$test\BackgroundHoverTest.cs" "$test\CaptionPaintTest.cs" "$PSScriptRoot\Capture.cs"
if($LASTEXITCODE){throw "Capture host compilation failed"}
$fixture=(Resolve-Path "$PSScriptRoot\fixtures").ProviderPath
$fixturePage=Join-Path $fixture 'stream.html'
[IO.File]::WriteAllText($fixturePage,([IO.File]::ReadAllText($fixturePage)).Replace("['Football','sample-1.jpg']", "['Soccer','sample-1.jpg']"))
foreach($kind in @('sports','esports','live','windowed','fullscreen','open-streams','context')){
  & $hostExe "$env:RUNNER_TEMP\profile-$kind" $fixture $Out --capture $kind
  if($LASTEXITCODE){throw "Capture failed for $kind"}
}
Remove-Item $hostExe
