param([Parameter(Mandatory)][string]$Output)
$ErrorActionPreference='Stop'
New-Item -ItemType Directory -Force -Path $Output | Out-Null
$v=New-Object -ComObject SAPI.SpVoice
$cat=New-Object -ComObject SAPI.SpObjectTokenCategory
$cat.SetId('HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Speech_OneCore\Voices', $false)
$voices=$cat.EnumerateTokens('','')
$tokens=@{}
for($i=0;$i -lt $voices.Count;$i++){
 $token=$voices.Item($i)
 if($token.Id -match 'ruRU_Irina'){$tokens.i=$token}
 if($token.Id -match 'ruRU_Pavel'){$tokens.p=$token}
}
$rows=Get-Content "$PSScriptRoot/Voices.json" -Raw -Encoding utf8 | ConvertFrom-Json
foreach($r in $rows){
 if($r.key -notmatch '^\w+$'){throw 'Invalid key'}
 $v.Voice=$tokens[$r.sex]
 $v.Rate=$r.rate
 $f=New-Object -ComObject SAPI.SpFileStream
 $f.Open((Join-Path $Output ($r.key+'.wav')),3,$false)
 try{$v.AudioOutputStream=$f;[void]$v.Speak($r.text,16)}finally{$f.Close()}
}
$rows.Count
