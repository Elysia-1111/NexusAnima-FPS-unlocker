param([Parameter(Mandatory=$true)][string]$NativeCompiler)
$ErrorActionPreference='Stop'
$repositoryRoot=Split-Path -Parent $PSScriptRoot
$testOutput=Join-Path $PSScriptRoot 'bin'
$mockDirectory=Join-Path $testOutput 'native-test'
New-Item -ItemType Directory -Path $mockDirectory -Force | Out-Null
& (Join-Path $repositoryRoot 'build.ps1') -OutputPath (Join-Path $testOutput 'NexusAnimaFPS.exe') -NativeCompiler $NativeCompiler
$native=Join-Path $repositoryRoot 'native\bin'
$profileFile=Join-Path $repositoryRoot 'profiles.json'
$gameProfiles=Get-Content -LiteralPath $profileFile -Raw -Encoding UTF8 | ConvertFrom-Json
& $NativeCompiler -shared -Wall '-I' $native -o (Join-Path $mockDirectory 'UnityPlayer.dll') (Join-Path $PSScriptRoot 'mock_unity.c') -lkernel32
if($LASTEXITCODE -ne 0){throw 'Mock engine compilation failed.'}
& $NativeCompiler '-Wl,-subsystem=windows' -Wall -o (Join-Path $mockDirectory 'NexusAnima.exe') (Join-Path $PSScriptRoot 'mock_game.c') -lkernel32
if($LASTEXITCODE -ne 0){throw 'Mock process compilation failed.'}
foreach($gameProfile in $gameProfiles){if($gameProfile.ExeName -ne 'NexusAnima.exe'){Copy-Item -LiteralPath (Join-Path $mockDirectory 'NexusAnima.exe') -Destination (Join-Path $mockDirectory $gameProfile.ExeName) -Force}}
$csharpCompiler=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$source=Join-Path $repositoryRoot 'src'
$native=Join-Path $repositoryRoot 'native\bin'
foreach($suite in @('WorkerTests','StartupWorkerTests')){
    $executable=Join-Path $testOutput ($suite+'.exe')
    & $csharpCompiler /nologo /target:exe /platform:x64 /optimize+ /utf8output "/out:$executable" "/resource:$profileFile,profiles.json" "/resource:$native\NexusAnimaFpsWorker.dll,NexusAnimaFpsWorker.dll" "/resource:$native\NexusAnimaBootstrap.bin,NexusAnimaBootstrap.bin" /reference:System.dll /reference:System.Core.dll /reference:System.Runtime.Serialization.dll (Join-Path $PSScriptRoot ($suite+'.cs')) "$source\Native.cs" "$source\Profile.cs" "$source\Session.cs" "$source\WorkerBridge.cs"
    if($LASTEXITCODE -ne 0){throw "$suite compilation failed."}
    foreach($gameProfile in $gameProfiles){
        & $executable $gameProfile.ExeName | Tee-Object -FilePath (Join-Path $testOutput ($suite+'-'+$gameProfile.Id+'.txt'))
        if($LASTEXITCODE -ne 0){throw "$suite failed for $($gameProfile.ExeName)."}
    }
}
