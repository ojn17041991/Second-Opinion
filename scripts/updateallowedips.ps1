$ip = (Invoke-RestMethod https://api4.ipify.org).Trim()
$path = Join-Path $PSScriptRoot '..\pipelines\cicd\ips.json'

$json = "{`n    `"allowedIpRanges`": [`n        `"$ip/32`"`n    ]`n}`n"
[System.IO.File]::WriteAllText($path, $json, [System.Text.UTF8Encoding]::new($false))

Write-Host "Updated $path to allow $ip/32"
