@echo off
setlocal EnableExtensions DisableDelayedExpansion
pushd "%~dp0" || exit /b 1
set "result=1"
set "ps=%SystemRoot%\System32\WindowsPowerShell\v1.0\powershell.exe"
set "cs=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%cs%" (
  echo .NET Framework x64 compiler missing.
  goto done
)
if not exist "dist" mkdir "dist" || goto done

rem Embed the exact patch digest in the executable.
"%ps%" -NoProfile -NonInteractive -Command ^
  "$ErrorActionPreference='Stop';" ^
  "$digest=[Security.Cryptography.SHA256]::Create().ComputeHash([IO.File]::ReadAllBytes('patch.json'));" ^
  "[IO.File]::WriteAllText('dist\patch.sha256',[BitConverter]::ToString($digest).Replace('-',''))" || goto done
"%cs%" /nologo /optimize+ /platform:x64 /target:exe /codepage:65001 /r:System.Web.Extensions.dll ^
  /resource:dist\patch.sha256,patch.sha256 /out:dist\DesktopZh.exe DesktopZh.cs || goto done

rem Include only release files. Do not zip the working directory.
"%ps%" -NoProfile -NonInteractive -Command ^
  "$ErrorActionPreference='Stop';" ^
  "[void][Reflection.Assembly]::Load('System.IO.Compression.FileSystem, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089');" ^
  "$files=@('DesktopZh.cs','patch.json','LICENSE','docs\LICENSE-desktop.txt')+[IO.Directory]::GetFiles('package','*.cmd')+[IO.Directory]::GetFiles('package','*.txt');" ^
  "if($files.Count -ne 8){throw 'Unexpected package files'};" ^
  "$out='dist\GitHubDesktop-4.0.1-zh-CN.zip'; $tmp=$out+'.'+[Guid]::NewGuid().ToString('N')+'.tmp';" ^
  "$zip=[IO.Compression.ZipFile]::Open($tmp,'Create');" ^
  "try {foreach($f in $files){[IO.File]::Copy($f,('dist\'+[IO.Path]::GetFileName($f)),$true)};" ^
  "foreach($f in ($files+@('DesktopZh.exe'))){$name=[IO.Path]::GetFileName($f); [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip,('dist\'+$name),$name)}}" ^
  "finally {$zip.Dispose()};" ^
  "if([IO.File]::Exists($out)){[IO.File]::Replace($tmp,$out,[System.Management.Automation.Language.NullString]::Value)}else{[IO.File]::Move($tmp,$out)};" ^
  "$sha=[Security.Cryptography.SHA256]::Create().ComputeHash([IO.File]::ReadAllBytes($out));" ^
  "Write-Output $out ([BitConverter]::ToString($sha).Replace('-',''))" || goto done
set "result=0"
:done
popd
exit /b %result%
