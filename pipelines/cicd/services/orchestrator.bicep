targetScope = 'subscription'

import { getAppsName, getContainerAppEnvironmentName, getApiServiceEnvironmentVariableName, getInternalContainerAppUrl, getApplicationInsightsName, getMonitorName, getSharedName, getServiceBusNamespace, getKeyVaultName, getCommunicationServiceName, getEmailServiceName } from '../../helpers/naming.bicep'

@allowed(['pre', 'prod'])
@description('Environment name, used as the name suffix.')
param environment string

@allowed(['so'])
@description('Project name, shortened for resource naming.')
param projectName string

@description('Container image tag to deploy. Must be supplied at deployment time.')
param tag string = ''

@description('Whether external ingress should only accept the IP ranges in ips.json.')
param enforceIpRestrictions bool = false

@description('Service definitions loaded from services.json file.')
var services = json(loadTextContent('../services.json')).services

@description('IP ranges in CIDR notation allowed to reach external ingress, loaded from ips.json file.')
var allowedIpRanges = json(loadTextContent('../ips.json')).allowedIpRanges
@description('Internal addresses of API services in the Container Apps environment.')
var apiServiceEnvironmentVariables = map(filter(services, service => service.type == 'api' && !service.externalIngress), service => {
  name: getApiServiceEnvironmentVariableName(service.name)
  value: getInternalContainerAppUrl(projectName, service.name, environment, containerAppEnvironment.properties.defaultDomain)
})

resource containerAppEnvironment 'Microsoft.App/managedEnvironments@2024-03-01' existing = {
  name: getContainerAppEnvironmentName(projectName, environment)
  scope: resourceGroup(getAppsName(projectName, environment))
}

resource communicationService 'Microsoft.Communication/communicationServices@2023-04-01' existing = {
  name: getCommunicationServiceName(subscription().id, projectName, environment)
  scope: resourceGroup(getSharedName(projectName, environment))
}

resource emailService 'Microsoft.Communication/emailServices@2023-04-01' existing = {
  name: getEmailServiceName(subscription().id, projectName, environment)
  scope: resourceGroup(getSharedName(projectName, environment))
}

resource azureManagedDomain 'Microsoft.Communication/emailServices/domains@2023-04-01' existing = {
  parent: emailService
  name: 'AzureManagedDomain'
}

resource keyVault 'Microsoft.KeyVault/vaults@2023-07-01' existing = {
  name: getKeyVaultName(subscription().id, projectName, environment)
  scope: resourceGroup(getSharedName(projectName, environment))
}

resource applicationInsights 'Microsoft.Insights/components@2020-02-02' existing = {
  name: getApplicationInsightsName(projectName, environment)
  scope: resourceGroup(getMonitorName(projectName, environment))
}

module rbac './rbac/apps.bicep' = [for service in services: {
  name: 'cicd-rbac-${service.name}'
  scope: resourceGroup(getAppsName(projectName, environment))
  params: {
    environment: environment
    projectName: projectName
    serviceName: service.name
  }
}]

module shared './service/shared.bicep' = [for (service, i) in services: {
  name: 'cicd-shared-${service.name}'
  scope: resourceGroup(getSharedName(projectName, environment))
  params: {
    environment: environment
    projectName: projectName
    principalId: rbac[i].outputs.managedIdentityPrincipalId
    serviceType: service.type
  }
}]

module apps './service/apps.bicep' = [for (service, i) in services: {
  name: 'cicd-apps-${service.name}'
  scope: resourceGroup(getAppsName(projectName, environment))
  params: {
    environment: environment
    projectName: projectName
    serviceName: service.name
    externalIngress: service.externalIngress
    enforceIpRestrictions: enforceIpRestrictions
    allowedIpRanges: allowedIpRanges
    managedIdentityId: rbac[i].outputs.managedIdentityId
    managedIdentityClientId: rbac[i].outputs.managedIdentityClientId
    containerAppEnvironmentId: containerAppEnvironment.id
    applicationInsightsConnectionString: applicationInsights.properties.ConnectionString
    serviceBusNamespace: getServiceBusNamespace(subscription().id, projectName, environment)
    keyVaultUrl: keyVault.properties.vaultUri
    communicationEndpoint: 'https://${communicationService.properties.hostName}'
    emailSenderAddress: 'DoNotReply@${azureManagedDomain.properties.fromSenderDomain}'
    apiServiceEnvironmentVariables: apiServiceEnvironmentVariables
    tag: tag
  }
  dependsOn: [
    shared[i]
  ]
}]

output servicePrincipalIds array = [for (svc, i) in services: rbac[i].outputs.managedIdentityPrincipalId]
