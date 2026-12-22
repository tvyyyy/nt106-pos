param([string]$BaseUrl = "http://localhost:5227")
$ErrorActionPreference = "Stop"
$token = Read-Host "Customer JWT" -MaskInput
$groups = Get-Content "$PSScriptRoot/vietnamese-questions.json" -Raw | ConvertFrom-Json
foreach ($group in $groups) {
    $session = [guid]::NewGuid()
    foreach ($question in $group) {
        $json = @{sessionId=$session; message=$question} | ConvertTo-Json
        $answer = Invoke-RestMethod "$BaseUrl/api/chat" -Method Post -ContentType "application/json; charset=utf-8" -Headers @{Authorization="Bearer $token"} -Body $json
        [pscustomobject]@{Question=$question; Answer=$answer.data.text}
        Start-Sleep -Seconds 7
    }
}
