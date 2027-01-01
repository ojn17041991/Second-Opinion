targetScope = 'subscription'

import { getAppsName, getContainerAppEnvironmentName, getApplicationInsightsName, getMonitorName, getSharedName, getAppConfigurationName, getServiceRbacDeploymentName, getServiceSharedDeploymentName, getServiceAppsDeploymentName } from '../../helpers/naming.bicep'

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

@description('Internal API service names whose base URLs are published to App Configuration.')
var internalApiServiceNames = map(filter(services, service => service.type == 'api' && !service.externalIngress), service => service.name)

resource containerAppEnvironment 'Microsoft.App/managedEnvironments@2024-03-01' existing = {
  name: getContainerAppEnvironmentName(projectName, environment)
  scope: resourceGroup(getAppsName(projectName, environment))
}

resource appConfiguration 'Microsoft.AppConfiguration/configurationStores@2024-05-01' existing = {
  name: getAppConfigurationName(subscription().id, projectName, environment)
  scope: resourceGroup(getSharedName(projectName, environment))
}

resource applicationInsights 'Microsoft.Insights/components@2020-02-02' existing = {
  name: getApplicationInsightsName(projectName, environment)
  scope: resourceGroup(getMonitorName(projectName, environment))
}

module rbac './rbac/apps.bicep' = [for service in services: {
  name: getServiceRbacDeploymentName(service.name)
  scope: resourceGroup(getAppsName(projectName, environment))
  params: {
    environment: environment
    projectName: projectName
    serviceName: service.name
  }
}]

module shared './service/shared.bicep' = [for (service, i) in services: {
  name: getServiceSharedDeploymentName(service.name)
  scope: resourceGroup(getSharedName(projectName, environment))
  params: {
    environment: environment
    projectName: projectName
    principalId: rbac[i].outputs.managedIdentityPrincipalId
    serviceType: service.type
  }
}]

module appConfigurationSettings './service/appconfiguration.bicep' = {
  name: 'cicd-appconfiguration'
  scope: resourceGroup(getSharedName(projectName, environment))
  params: {
    environment: environment
    projectName: projectName
    serviceNames: internalApiServiceNames
    containerAppEnvironmentDefaultDomain: containerAppEnvironment.properties.defaultDomain
  }
}

module apps './service/apps.bicep' = [for (service, i) in services: {
  name: getServiceAppsDeploymentName(service.name)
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
    appConfigurationEndpoint: appConfiguration.properties.endpoint
    tag: tag
  }
  dependsOn: [
    shared[i]
    appConfigurationSettings
  ]
}]

output servicePrincipalIds array = [for (svc, i) in services: rbac[i].outputs.managedIdentityPrincipalId]
