param([string]$App,[string]$Output)
$ErrorActionPreference='Stop'
$App=(Resolve-Path -LiteralPath $App).ProviderPath
$src="$env:RUNNER_TEMP\source";$bin="$env:RUNNER_TEMP\compiler-tools"
dotnet tool install ilspycmd --tool-path $bin --version 9.1.0.7988
if($LASTEXITCODE){ throw 'Could not install pinned C# source recovery tool' }
& "$bin\ilspycmd.exe" -p -lv CSharp7_3 -r $App -o $src "$App\PanePilot.exe"
if($LASTEXITCODE){throw 'Source recovery failed'}
$p=(Get-ChildItem $src -Filter Desk.cs -Recurse).FullName
$s=[IO.File]::ReadAllText($p)
function Change([string]$before,[string]$after,[int]$count) {
    if(([regex]::Matches($script:s,[regex]::Escape($before))).Count -ne $count){
        Write-Host 'Share preference expressions:'
        ($script:s -split [Environment]::NewLine) | Where-Object {$_ -match 'shareAudio(File|AtStartup|\.Checked)|setPreference\('} | Write-Host
        throw "Unexpected source around $before"
    }
    $script:s=$script:s.Replace($before,$after)
}
Change 'window-share-audio.enabled' 'window-share-audio.disabled' 1
Change 'File.Exists(shareAudioFile)' '!File.Exists(shareAudioFile)' 2
Change 'shareAudioFile, !shareAudio.Checked' 'shareAudioFile, shareAudio.Checked' 1
Change 'Use this if you hear playback but viewers hear silence when sharing the PanePilot window. Restart PanePilot to apply.' 'Enabled by default for Discord window sharing. Restart PanePilot after changing this setting.' 1
[IO.File]::WriteAllText($p,$s)
$attrs=(Get-ChildItem $src -Filter 'AssemblyInfo.cs' -Recurse).FullName
$v=[IO.File]::ReadAllText($attrs)
if(!$v.Contains('1.0.0.42')){throw 'Wrong base assembly version'}
[IO.File]::WriteAllText($attrs,$v.Replace('1.0.0.42','1.0.0.43'))
$dest=Join-Path $Output PanePilot
New-Item $dest -Type Directory -Force | Out-Null
Copy-Item "$App\*" $dest
$csc=Get-ChildItem 'C:/Program Files/Microsoft Visual Studio' -Filter csc.exe -Recurse | Where-Object FullName -match 'Roslyn.bincore|Roslyn.csc\.exe' | Select-Object -First 1 -ExpandProperty FullName
if(!$csc){throw 'Visual Studio Roslyn compiler unavailable'}
$fw=(Get-Item 'C:/Program Files (x86)/Reference Assemblies/Microsoft/Framework/.NETFramework/v4.8').FullName
$refs=@('mscorlib','System','System.Core','System.Windows.Forms','System.Drawing','System.Xml','System.Xml.Linq','System.Net.Http')|ForEach-Object{"/r:$fw\$_.dll"}
$js=@('PaneVolume.js','PaneRecovery.js')|ForEach-Object{$f=Get-ChildItem $src -Recurse -Filter $_|Select-Object -First 1;if(!$f){throw "Missing resource $_"};"/resource:$($f.FullName),$_"}
$files=@(Get-ChildItem $src -Filter '*.cs' -Recurse|Select-Object -ExpandProperty FullName)
& $csc /nologo /noconfig /nostdlib+ /target:winexe /platform:x64 /main:Desk /deterministic+ /optimize+ /codepage:65001 /langversion:7.3 "/out:$dest\PanePilot.exe" "/win32icon:$PSScriptRoot\PanePilot.ico" @refs "/r:$App\Microsoft.Web.WebView2.Core.dll" "/r:$App\Microsoft.Web.WebView2.WinForms.dll" @js @files
if($LASTEXITCODE){throw 'Compiling the portable application failed'}
