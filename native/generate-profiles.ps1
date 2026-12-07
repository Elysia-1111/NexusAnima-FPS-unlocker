param([Parameter(Mandatory=$true)][string]$ProfilePath,[Parameter(Mandatory=$true)][string]$OutputPath)
$ErrorActionPreference='Stop'
$gameProfiles=@(Get-Content -LiteralPath $ProfilePath -Raw -Encoding UTF8 | ConvertFrom-Json | Where-Object {$_.UnlockMode -ne 'registry'})
$headerLines=New-Object 'System.Collections.Generic.List[string]'
$headerLines.Add('/* Generated from profiles.json; do not edit. */')
$headerLines.Add('typedef struct EngineSignature { DWORD rva, length; const BYTE *bytes; } EngineSignature;')
$headerLines.Add('typedef struct EngineProfile { const WCHAR *exe, *engine; DWORD fps_rva; EngineSignature code[4]; } EngineProfile;')
for($profileIndex=0;$profileIndex -lt $gameProfiles.Count;$profileIndex++){
    $gameProfile=$gameProfiles[$profileIndex]
    if($gameProfile.ExeName -notmatch '^[A-Za-z0-9]+\.exe$' -or $gameProfile.CodeRvas.Count -ne 4 -or $gameProfile.CodeHex.Count -ne 4){throw 'Invalid game profile.'}
    for($signatureIndex=0;$signatureIndex -lt 4;$signatureIndex++){
        $hex=$gameProfile.CodeHex[$signatureIndex]
        if($hex -notmatch '^(?:[0-9a-f]{2}){7,64}$'){throw 'Invalid engine signature.'}
        $bytes=([regex]::Matches($hex,'..') | ForEach-Object {'0x'+$_.Value}) -join ','
        $headerLines.Add("static const BYTE profile_${profileIndex}_signature_${signatureIndex}[]={$bytes};")
    }
}
$headerLines.Add('static const EngineProfile engine_profiles[]={')
for($profileIndex=0;$profileIndex -lt $gameProfiles.Count;$profileIndex++){
    $gameProfile=$gameProfiles[$profileIndex]
    $engineName=if($gameProfile.EngineName){$gameProfile.EngineName}else{'UnityPlayer.dll'}
    if($engineName -notmatch '^[A-Za-z0-9]+\.(dll|exe)$'){throw 'Invalid engine module name.'}
    $headerLines.Add('{L"'+$gameProfile.ExeName+'",L"'+$engineName+'",0x'+([int]$gameProfile.FpsRva).ToString('x')+',{')
    for($signatureIndex=0;$signatureIndex -lt 4;$signatureIndex++){
        $headerLines.Add(('{{0x{0:x},sizeof(profile_{1}_signature_{2}),profile_{1}_signature_{2}}},' -f [int]$gameProfile.CodeRvas[$signatureIndex],$profileIndex,$signatureIndex))
    }
    $headerLines.Add('}},')
}
$headerLines.Add('};')
$headerLines.Add('#define ENGINE_PROFILE_COUNT (sizeof(engine_profiles)/sizeof(engine_profiles[0]))')
[IO.File]::WriteAllLines($OutputPath,$headerLines,[Text.Encoding]::ASCII)
