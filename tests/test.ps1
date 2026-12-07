param([Parameter(Mandatory=$true)][string]$NativeCompiler)
$ErrorActionPreference='Stop'
$repositoryRoot=Split-Path -Parent $PSScriptRoot
$testOutput=Join-Path $PSScriptRoot 'bin'
$mockDirectory=Join-Path $testOutput 'native-test'
New-Item -ItemType Directory -Path $mockDirectory -Force | Out-Null
& (Join-Path $repositoryRoot 'build.ps1') -OutputPath (Join-Path $testOutput 'FireFly Unlocker.exe') -NativeCompiler $NativeCompiler
$native=Join-Path $repositoryRoot 'native\bin'
$profileFile=Join-Path $repositoryRoot 'profiles.json'
$gameProfiles=@(Get-Content -LiteralPath $profileFile -Raw -Encoding UTF8 | ConvertFrom-Json | Where-Object {$_.UnlockMode -ne 'registry'})
& $NativeCompiler -shared -Wall '-I' $native -o (Join-Path $mockDirectory 'UnityPlayer.dll') (Join-Path $PSScriptRoot 'mock_unity.c') -lkernel32
if($LASTEXITCODE -ne 0){throw 'Mock engine compilation failed.'}
& $NativeCompiler '-Wl,-subsystem=windows' -Wall -o (Join-Path $mockDirectory 'NexusAnima.exe') (Join-Path $PSScriptRoot 'mock_game.c') -lkernel32
if($LASTEXITCODE -ne 0){throw 'Mock process compilation failed.'}
function Initialize-MockMainImage([string]$Path,$Profile) {
    $stream=[IO.File]::Open($Path,[IO.FileMode]::Open,[IO.FileAccess]::ReadWrite)
    $reader=New-Object IO.BinaryReader($stream)
    try {
        $stream.Position=0x3c;$peOffset=$reader.ReadUInt32()
        $stream.Position=$peOffset+6;$count=$reader.ReadUInt16()
        $stream.Position=$peOffset+20;$optionalSize=$reader.ReadUInt16()
        $sections=@()
        for($index=0;$index -lt $count;$index++) {
            $stream.Position=$peOffset+24+$optionalSize+40*$index+12
            $sections+=,[pscustomobject]@{Rva=$reader.ReadUInt32();RawSize=$reader.ReadUInt32();Offset=$reader.ReadUInt32()}
        }
        $patches=@([pscustomobject]@{Rva=$Profile.FpsRva;Bytes=[BitConverter]::GetBytes([int]60)})
        for($index=0;$index -lt 4;$index++) {
            [byte[]]$bytes=[regex]::Matches($Profile.CodeHex[$index],'..') | ForEach-Object {[Convert]::ToByte($_.Value,16)}
            $patches+=,[pscustomobject]@{Rva=$Profile.CodeRvas[$index];Bytes=$bytes}
        }
        foreach($patch in $patches) {
            $section=$sections | Where-Object {$patch.Rva -ge $_.Rva -and $patch.Rva+$patch.Bytes.Length -le $_.Rva+$_.RawSize} | Select-Object -First 1
            if(-not $section){throw 'Mock image does not contain the required test arena.'}
            $stream.Position=$section.Offset+$patch.Rva-$section.Rva
            $stream.Write($patch.Bytes,0,$patch.Bytes.Length)
        }
        $stream.Flush()
    } finally {$reader.Dispose();$stream.Dispose()}
}
foreach($gameProfile in $gameProfiles){
    if($gameProfile.EngineName -eq $gameProfile.ExeName){
        $mainMock=Join-Path $mockDirectory $gameProfile.ExeName
        & $NativeCompiler '-Wl,-subsystem=windows' -Wall -o $mainMock (Join-Path $PSScriptRoot 'mock_main_game.c') -lkernel32
        if($LASTEXITCODE -ne 0){throw 'Main-image fixture compilation failed.'}
        Initialize-MockMainImage $mainMock $gameProfile
    } elseif($gameProfile.ExeName -ne 'NexusAnima.exe') {
        Copy-Item -LiteralPath (Join-Path $mockDirectory 'NexusAnima.exe') -Destination (Join-Path $mockDirectory $gameProfile.ExeName) -Force
    }
}
$csharpCompiler=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$source=Join-Path $repositoryRoot 'src'
$native=Join-Path $repositoryRoot 'native\bin'
foreach($suite in @('WorkerTests','StartupWorkerTests')){
    $executable=Join-Path $testOutput ($suite+'.exe')
    & $csharpCompiler /nologo /target:exe /platform:x64 /optimize+ /utf8output "/out:$executable" "/resource:$profileFile,profiles.json" "/resource:$native\NexusAnimaFpsWorker.dll,NexusAnimaFpsWorker.dll" "/resource:$native\NexusAnimaBootstrap.bin,NexusAnimaBootstrap.bin" /reference:System.dll /reference:System.Core.dll /reference:System.Runtime.Serialization.dll /reference:System.Web.Extensions.dll (Join-Path $PSScriptRoot ($suite+'.cs')) "$source\Native.cs" "$source\Profile.cs" "$source\Strings.cs" "$source\Session.cs" "$source\WorkerBridge.cs" "$source\RegistryFrameSettings.cs"
    if($LASTEXITCODE -ne 0){throw "$suite compilation failed."}
    foreach($gameProfile in $gameProfiles){
        & $executable $gameProfile.ExeName | Tee-Object -FilePath (Join-Path $testOutput ($suite+'-'+$gameProfile.Id+'.txt'))
        if($LASTEXITCODE -ne 0){throw "$suite failed for $($gameProfile.ExeName)."}
    }
}
