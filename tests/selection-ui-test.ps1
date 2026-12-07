$ErrorActionPreference='Stop'
$repositoryRoot=Split-Path -Parent $PSScriptRoot
$testOutput=Join-Path $PSScriptRoot 'bin'
New-Item -ItemType Directory -Path $testOutput -Force | Out-Null
$sources=Get-ChildItem -LiteralPath (Join-Path $repositoryRoot 'src') -Filter '*.cs' | ForEach-Object { $_.FullName }
$profileFile=Join-Path $repositoryRoot 'profiles.json'
$iconResources=Get-ChildItem -LiteralPath (Join-Path $repositoryRoot 'assets') -Filter '*.ico' | ForEach-Object { '/resource:'+ $_.FullName +','+ $_.Name }
$executable=Join-Path $testOutput 'SelectionUiTests.exe'
$compiler=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
& $compiler /nologo /target:exe /platform:x64 /optimize+ /utf8output /main:NexusAnima240.SelectionUiTests "/out:$executable" "/resource:$profileFile,profiles.json" $iconResources /reference:System.dll /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Runtime.Serialization.dll /reference:System.Web.Extensions.dll (Join-Path $PSScriptRoot 'SelectionUiTests.cs') $sources
if($LASTEXITCODE -ne 0){throw 'Selection UI tests compilation failed.'}
& $executable | Tee-Object -FilePath (Join-Path $testOutput 'SelectionUiTests.txt')
if($LASTEXITCODE -ne 0){throw 'Selection UI tests failed.'}
