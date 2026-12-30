<#
.SYNOPSIS
Creates a new API or worker service from a template.

.DESCRIPTION
Prompts for a service type and name, copies the matching template into src,
adds the service to pipelines\cicd\services.json, adds its projects to
src\Second-Opinion.slnx under a /<name>/ solution folder, and adds a debug
configuration for its host project to .vscode\launch.json.

.EXAMPLE
.\scripts\createsolution.ps1
#>
$ServiceTypes = @{
    worker = @{ Template = 'WorkerTemplate'; ExternalIngress = $false; HostFolder = 'Worker' }
    api    = @{ Template = 'ApiTemplate'; ExternalIngress = $true; HostFolder = 'Api' }
}

$NamePattern = '^[A-Za-z][A-Za-z0-9]*$'
$RepoRootLocation = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$ServicesFile = Join-Path $RepoRootLocation 'pipelines\cicd\services.json'
$SolutionFile = Join-Path $RepoRootLocation 'src\Second-Opinion.slnx'
$LaunchFile = Join-Path $RepoRootLocation '.vscode\launch.json'
$AllServicesCompound = 'All Services'

function Read-ServiceType {
    do {
        $type = (Read-Host 'Service type (Worker or API)').Trim().ToLowerInvariant()
        if (-not $ServiceTypes.ContainsKey($type)) {
            Write-Host "Invalid type '$type'. Enter Worker or API." -ForegroundColor Red
        }
    } until ($ServiceTypes.ContainsKey($type))

    return $type
}

function Read-ServiceName {
    do {
        $name = (Read-Host 'Service name').Trim()
        $isValid = $name -match $NamePattern
        if (-not $isValid) {
            Write-Host "Invalid name '$name'. Use letters and digits, starting with a letter." -ForegroundColor Red
        }
    } until ($isValid)

    return $name
}

function Get-ServicesConfig {
    return Get-Content $ServicesFile -Raw | ConvertFrom-Json
}

function Test-ServiceNameTaken {
    param(
        [Parameter(Mandatory)][string]$Name,
        [Parameter(Mandatory)]$Services
    )

    $folderExists = Test-Path (Join-Path $RepoRootLocation "src\$Name")
    $entryExists = @($Services.services | Where-Object { $_.name -ieq $Name }).Count -gt 0

    return $folderExists -or $entryExists
}

function Copy-TemplateFiles {
    param(
        [Parameter(Mandatory)][string]$TemplateLocation,
        [Parameter(Mandatory)][string]$DestinationLocation
    )

    Get-ChildItem $TemplateLocation -Recurse -File -Force |
    Where-Object { $_.FullName.Substring($TemplateLocation.Length) -notmatch '[\\/](bin|obj|\.vs)([\\/]|$)' } |
    ForEach-Object {
        $relative = $_.FullName.Substring($TemplateLocation.Length).TrimStart('\', '/')
        $destination = Join-Path $DestinationLocation $relative
        New-Item -ItemType Directory -Path (Split-Path $destination) -Force | Out-Null
        Copy-Item $_.FullName $destination
    }
}

function Update-TemplateContent {
    param(
        [Parameter(Mandatory)][string]$Location,
        [Parameter(Mandatory)][string]$TemplateName,
        [Parameter(Mandatory)][string]$Name
    )

    $encoding = New-Object System.Text.UTF8Encoding($false)
    Get-ChildItem $Location -Recurse -File -Force |
        Where-Object { $_.Extension -in '.cs', '.csproj', '.slnx', '.sln', '.json', '.md', '.props', '.targets', '.config' -or $_.Name -eq 'Dockerfile' } |
        ForEach-Object {
            $content = [System.IO.File]::ReadAllText($_.FullName)
            $updated = $content.Replace($TemplateName, $Name)
            if ($updated -cne $content) {
                [System.IO.File]::WriteAllText($_.FullName, $updated, $encoding)
            }
        }
}

function Rename-TemplateItems {
    param(
        [Parameter(Mandatory)][string]$Location,
        [Parameter(Mandatory)][string]$TemplateName,
        [Parameter(Mandatory)][string]$Name
    )

    # Deepest first so parent folders are renamed after their children.
    Get-ChildItem $Location -Recurse -Force |
        Where-Object { $_.Name.Contains($TemplateName) } |
        Sort-Object { $_.FullName.Length } -Descending |
        ForEach-Object { Rename-Item $_.FullName $_.Name.Replace($TemplateName, $Name) }
}

function Add-ServiceToSolution {
    param(
        [Parameter(Mandatory)][string]$Name,
        [Parameter(Mandatory)][string]$Location
    )

    $projects = Get-ChildItem $Location -Recurse -Filter '*.csproj' -File |
        Where-Object { $_.FullName -notmatch '[\\/](bin|obj)[\\/]' } |
        ForEach-Object { $_.FullName }

    dotnet sln $SolutionFile add $projects --solution-folder "/$Name/"
    if ($LASTEXITCODE -ne 0) {
        throw "Failed to add $Name to $SolutionFile."
    }
}

function Add-ServiceLaunchConfiguration {
    param(
        [Parameter(Mandatory)][string]$Name,
        [Parameter(Mandatory)][string]$Type
    )

    $hostFolder = $ServiceTypes[$Type].HostFolder
    $configName = "$Name $hostFolder"

    if (Test-Path $LaunchFile) {
        $launch = Get-Content $LaunchFile -Raw | ConvertFrom-Json
    }
    else {
        $launch = [pscustomobject]@{ version = '0.2.0'; configurations = @() }
    }

    $launch.configurations = @($launch.configurations) + [pscustomobject]@{
        name        = $configName
        type        = 'dotnet'
        request     = 'launch'
        projectPath = "`${workspaceFolder}/src/$Name/$hostFolder/$hostFolder.csproj"
    }

    $compound = @($launch.compounds | Where-Object { $_ -and $_.name -eq $AllServicesCompound }) | Select-Object -First 1
    if ($compound) {
        $compound.configurations = @($compound.configurations) + $configName
    }
    else {
        $launch | Add-Member -NotePropertyName compounds -NotePropertyValue (@($launch.compounds | Where-Object { $_ }) + [pscustomobject]@{
            name           = $AllServicesCompound
            configurations = @($configName)
        }) -Force
    }

    $encoding = New-Object System.Text.UTF8Encoding($false)
    [System.IO.File]::WriteAllText($LaunchFile, (ConvertTo-LaunchJson -Launch $launch), $encoding)
}

function ConvertTo-LaunchJson {
    param([Parameter(Mandatory)]$Launch)

    $entries = foreach ($configuration in $Launch.configurations) {
        $properties = foreach ($property in $configuration.PSObject.Properties) {
            "            `"$($property.Name)`": `"$($property.Value)`""
        }
        @('        {', ($properties -join ",`n"), '        }') -join "`n"
    }

    $json = "{`n    `"version`": `"$($Launch.version)`",`n    `"configurations`": [`n" + ($entries -join ",`n") + "`n    ]"

    $compoundEntries = foreach ($compound in @($Launch.compounds | Where-Object { $_ })) {
        $names = (@($compound.configurations) | ForEach-Object { "`"$_`"" }) -join ', '
        @(
            '        {'
            "            `"name`": `"$($compound.name)`","
            "            `"configurations`": [$names]"
            '        }'
        ) -join "`n"
    }
    if ($compoundEntries) {
        $json += ",`n    `"compounds`": [`n" + ($compoundEntries -join ",`n") + "`n    ]"
    }

    return $json + "`n}`n"
}

function ConvertTo-ServicesJson {
    param([Parameter(Mandatory)]$Services)

    $entries = foreach ($service in $Services.services) {
        $ingress = ([bool]$service.externalIngress).ToString().ToLowerInvariant()
        @(
            '        {'
            "            `"name`": `"$($service.name)`","
            "            `"type`": `"$($service.type)`","
            "            `"externalIngress`": $ingress"
            '        }'
        ) -join "`n"
    }

    return "{`n    `"services`": [`n" + ($entries -join ",`n") + "`n    ]`n}"
}

function Add-ServiceEntry {
    param(
        [Parameter(Mandatory)][string]$Name,
        [Parameter(Mandatory)][string]$Type,
        [Parameter(Mandatory)]$Services
    )

    $encoding = New-Object System.Text.UTF8Encoding($false)
    $Services.services = @($Services.services) + [pscustomobject]@{
        name            = $Name
        type            = $Type
        externalIngress = $ServiceTypes[$Type].ExternalIngress
    }
    [System.IO.File]::WriteAllText($ServicesFile, (ConvertTo-ServicesJson -Services $Services), $encoding)
}

$type = Read-ServiceType
$templateName = $ServiceTypes[$type].Template
$templateLocation = Join-Path $RepoRootLocation "src\$templateName"

if (-not (Test-Path $templateLocation)) {
    Write-Host "$templateName is missing." -ForegroundColor Red
    return
}

$name = Read-ServiceName
$services = Get-ServicesConfig

if (Test-ServiceNameTaken -Name $name -Services $services) {
    Write-Host "$name already exists." -ForegroundColor Red
    return
}

$serviceLocation = Join-Path $RepoRootLocation "src\$name"

Copy-TemplateFiles -TemplateLocation $templateLocation -DestinationLocation $serviceLocation
Update-TemplateContent -Location $serviceLocation -TemplateName $templateName -Name $name
Rename-TemplateItems -Location $serviceLocation -TemplateName $templateName -Name $name
Add-ServiceEntry -Name $name -Type $type -Services $services
Add-ServiceToSolution -Name $name -Location $serviceLocation
Add-ServiceLaunchConfiguration -Name $name -Type $type

Write-Host "Created $name $type service." -ForegroundColor Green

