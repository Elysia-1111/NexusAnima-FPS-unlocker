param([Parameter(Mandatory=$true)][string]$NativeCompiler)
$ErrorActionPreference='Stop'
$repositoryRoot=Split-Path -Parent $PSScriptRoot
$testOutput=Join-Path $PSScriptRoot 'bin'
$mockDirectory=Join-Path $testOutput 'registry-process'
New-Item -ItemType Directory -Path $mockDirectory -Force | Out-Null
& $NativeCompiler '-Wl,-subsystem=windows' -Wall -o (Join-Path $mockDirectory 'BH3.exe') (Join-Path $PSScriptRoot 'mock_registry_game.c') -lkernel32
if($LASTEXITCODE -ne 0){throw 'Registry mock compilation failed.'}
[IO.File]::WriteAllText((Join-Path $mockDirectory 'UnityPlayer.dll'),'Owned path-validation fixture; never loaded.')
$source=Join-Path $repositoryRoot 'src'
$profileFile=Join-Path $repositoryRoot 'profiles.json'
$executable=Join-Path $testOutput 'RegistryTests.exe'
$compiler=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
& $compiler /nologo /target:exe /platform:x64 /optimize+ /utf8output "/out:$executable" "/resource:$profileFile,profiles.json" /reference:System.dll /reference:System.Core.dll /reference:System.Runtime.Serialization.dll /reference:System.Web.Extensions.dll (Join-Path $PSScriptRoot 'RegistryTests.cs') "$source\RegistryFrameSettings.cs" "$source\Native.cs" "$source\Profile.cs" "$source\Strings.cs" "$source\Session.cs" "$source\WorkerBridge.cs"
if($LASTEXITCODE -ne 0){throw 'Registry tests compilation failed.'}
& $executable | Tee-Object -FilePath (Join-Path $testOutput 'RegistryTests.txt')
if($LASTEXITCODE -ne 0){throw 'Registry tests failed.'}
