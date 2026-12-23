$ErrorActionPreference = "Stop"
Set-Location $PSScriptRoot
$zip = "$env:ProgramFiles\7-Zip"
$csc = "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$stage = New-Item -ItemType Directory -Path ("build-" + [guid]::NewGuid())
$names = "node.exe","yt-dlp.exe","ffmpeg.exe","ffprobe.exe"
$sizes = 94278448,23676803,231078400,230862848
for ($i=0; $i -lt 4; $i++) {
    $file = Get-Item (Join-Path deps $names[$i])
    if ($file.Length -ne $sizes[$i]) { throw "Unexpected size for $file" }
}
& "$zip\7z.exe" a -t7z -mx=3 "$stage\size.7z" "deps\node.exe" "deps\yt-dlp.exe" "deps\ffmpeg.exe" "deps\ffprobe.exe"
if ($LASTEXITCODE) { throw "7-Zip failed" }
& $csc /nologo /codepage:65001 /platform:x64 /target:winexe "/resource:$zip\7z.exe,7z.exe" "/resource:$zip\7z.dll,7z.dll" "/resource:$stage\size.7z,size.7z" /out:YouTubeMP3-Portable.exe Portable.cs
if ($LASTEXITCODE) { throw "Compilation failed" }
