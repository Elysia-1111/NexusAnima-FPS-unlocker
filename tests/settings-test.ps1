$ErrorActionPreference='Stop'
$repositoryRoot=Split-Path -Parent $PSScriptRoot
$testOutput=Join-Path $PSScriptRoot 'bin'
New-Item -ItemType Directory -Path $testOutput -Force | Out-Null
$source=Join-Path $repositoryRoot 'src'
$profileFile=Join-Path $repositoryRoot 'profiles.json'
$executable=Join-Path $testOutput 'SettingsTests.exe'
$compiler=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
& $compiler /nologo /target:exe /platform:x64 /optimize+ /utf8output "/out:$executable" "/resource:$profileFile,profiles.json" /reference:System.dll /reference:System.Core.dll /reference:System.Runtime.Serialization.dll /reference:System.Web.Extensions.dll (Join-Path $PSScriptRoot 'SettingsTests.cs') "$source\Settings.cs" "$source\Native.cs" "$source\Profile.cs" "$source\Strings.cs" "$source\Session.cs" "$source\WorkerBridge.cs" "$source\RegistryFrameSettings.cs"
if($LASTEXITCODE -ne 0){throw 'Settings tests compilation failed.'}
& $executable | Tee-Object -FilePath (Join-Path $testOutput 'SettingsTests.txt')
if($LASTEXITCODE -ne 0){throw 'Settings tests failed.'}
