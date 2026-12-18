<#
.SYNOPSIS
Creates an Azure identity for a GitHub deployment environment.

.DESCRIPTION
Requires Azure CLI, PowerShell 5.1+ and an existing `az login`.
Creates an app registration, service principal and GitHub OIDC federated
credential, then grants Contributor and Role Based Access Control Administrator
at subscription scope. No client secret is created.
Use the exact GitHub Environment name, including capitalization.

.EXAMPLE
.\creategithubdeploymentidentity.ps1
#>
$ErrorActionPreference = 'Stop'

$Repository = 'ojn17041991@40460862/Second-Opinion@1404175401'
$SubscriptionId = '4b3d0359-9e3b-4a16-ab8c-c3f872bc4f52'

function Read-Environment {
    do {
        $environment = (Read-Host 'GitHub environment name').Trim()
        if ([string]::IsNullOrWhiteSpace($environment)) {
            Write-Host 'Enter a GitHub environment name.' -ForegroundColor Red
        }
    } until (-not [string]::IsNullOrWhiteSpace($environment))

    return $environment
}

function New-AppRegistration($Name) {
    $clientId = az ad app create --display-name $Name --query appId --output tsv
    if ($LASTEXITCODE -ne 0) {
        throw 'Failed to create the app registration.'
    }
    return $clientId
}

function New-ServicePrincipal($ClientId) {
    $principalId = az ad sp create --id $ClientId --query id --output tsv
    if ($LASTEXITCODE -ne 0) {
        throw 'Failed to create the service principal.'
    }
    return $principalId
}

function Add-GitHubCredential($ClientId, $Environment) {
    $file = New-TemporaryFile
    try {
        $credential = @{
            name      = "github-$Environment"
            issuer    = 'https://token.actions.githubusercontent.com'
            subject   = "repo:${Repository}:environment:$Environment"
            audiences = @('api://AzureADTokenExchange')
        } | ConvertTo-Json

        [System.IO.File]::WriteAllText($file.FullName, $credential, (New-Object System.Text.UTF8Encoding($false)))
        az ad app federated-credential create --id $ClientId --parameters $file.FullName --output none
        if ($LASTEXITCODE -ne 0) {
            throw 'Failed to create the GitHub federated credential.'
        }
    }
    finally {
        Remove-Item -LiteralPath $file.FullName
    }
}

function Grant-Role($PrincipalId, $Role, $Scope) {
    az role assignment create `
        --assignee-object-id $PrincipalId `
        --assignee-principal-type ServicePrincipal `
        --role $Role `
        --scope $Scope `
        --output none
    if ($LASTEXITCODE -ne 0) {
        throw "Failed to assign the '$Role' role."
    }
}

$Environment = Read-Environment

az account set --subscription $SubscriptionId
if ($LASTEXITCODE -ne 0) {
    throw 'Failed to select the Azure subscription. Check that you are logged in with az login.'
}
$tenantId = az account show --query tenantId --output tsv
if ($LASTEXITCODE -ne 0) {
    throw 'Failed to get the Azure tenant ID.'
}
$scope = "/subscriptions/$SubscriptionId"

$clientId = New-AppRegistration "second-opinion-github-$Environment"
Write-Host "Created app registration with client ID: $clientId"
$principalId = New-ServicePrincipal $clientId
Add-GitHubCredential $clientId $Environment
Grant-Role $principalId 'Contributor' $scope
Grant-Role $principalId 'Role Based Access Control Administrator' $scope

[pscustomobject]@{
    AZURE_CLIENT_ID       = $clientId
    AZURE_TENANT_ID       = $tenantId
    AZURE_SUBSCRIPTION_ID = $SubscriptionId
}