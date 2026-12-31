targetScope = 'subscription'

import { getSharedName, getAppsName, getMonitorName } from '../helpers/naming.bicep'

@allowed(['dev', 'pre', 'prod'])
@description('Environment name, used as the name suffix.')
param environment string

@allowed(['so'])
@description('Project name, shortened for resource naming.')
param projectName string

@description('Whether to deploy shared resources.')
param shared bool

@description('Whether to deploy application and monitoring resources.')
param appsAndMonitoring bool

@description('Principal ID (user or service principal) for admin access to shared resources.')
param adminPrincipalId string

@description('Array of role assignments for admin access to shared resources. Each item should contain principalId and roleDefinitionId.')
param serviceBusAdminAssignments array

module resourceGroups 'resources/resourcegroups/resourcegroups.bicep' = {
  name: 'infra-resourceGroups'
  params: {
    environment: environment
    projectName: projectName
    shared: shared
    appsAndMonitoring: appsAndMonitoring
  }
}

module keyvault 'resources/keyvault/keyvault.bicep' = if (shared) {
  name: 'infra-keyvault'
  scope: resourceGroup(getSharedName(projectName, environment))
  params: {
    environment: environment
    projectName: projectName
  }
  dependsOn: [
    resourceGroups
  ]
}

module appConfiguration 'resources/appconfiguration/appconfiguration.bicep' = if (shared) {
  name: 'infra-appconfiguration'
  scope: resourceGroup(getSharedName(projectName, environment))
  params: {
    environment: environment
    projectName: projectName
  }
  dependsOn: [
    resourceGroups
  ]
}

module servicebus 'resources/servicebus/servicebus.bicep' = if (shared) {
  name: 'infra-servicebus'
  scope: resourceGroup(getSharedName(projectName, environment))
  params: {
    environment: environment
    projectName: projectName
  }
  dependsOn: [
    resourceGroups
  ]
}

module communication 'resources/communication/communication.bicep' = if (shared) {
  name: 'infra-communication'
  scope: resourceGroup(getSharedName(projectName, environment))
  params: {
    environment: environment
    projectName: projectName
  }
  dependsOn: [
    resourceGroups
  ]
}

module monitor 'resources/apps/monitor.bicep' = if (appsAndMonitoring) {
  name: 'infra-monitor'
  scope: resourceGroup(getMonitorName(projectName, environment))
  params: {
    environment: environment
    projectName: projectName
  }
  dependsOn: [
    resourceGroups
  ]
}

module apps 'resources/apps/apps.bicep' = if (appsAndMonitoring) {
  name: 'infra-apps'
  scope: resourceGroup(getAppsName(projectName, environment))
  params: {
    environment: environment
    projectName: projectName
    logAnalyticsWorkspaceId: monitor!.outputs.logAnalyticsWorkspaceId
  }
  dependsOn: [
    resourceGroups
  ]
}

module admin 'rbac/admin.bicep' = if (shared) {
  name: 'infra-admin'
  scope: resourceGroup(getSharedName(projectName, environment))
  params: {
    environment: environment
    projectName: projectName
    adminPrincipalId: adminPrincipalId
    serviceBusAdminAssignments: serviceBusAdminAssignments
  }
  dependsOn: [
    servicebus
    keyvault
    appConfiguration
    communication
  ]
}

module deployment 'rbac/deployment.bicep' = if (shared && environment != 'dev' && deployer().objectId != adminPrincipalId) {
  name: 'infra-deployment'
  scope: resourceGroup(getSharedName(projectName, environment))
  params: {
    environment: environment
    projectName: projectName
  }
  dependsOn: [
    appConfiguration
  ]
}

module appConfigurationSettings 'resources/appconfiguration/settings.bicep' = if (shared) {
  name: 'infra-appconfiguration-settings'
  scope: resourceGroup(getSharedName(projectName, environment))
  params: {
    environment: environment
    projectName: projectName
    communicationEndpoint: communication!.outputs.endpoint
    communicationSenderAddress: communication!.outputs.senderAddress
  }
  dependsOn: [
    appConfiguration
    keyvault
    servicebus
    admin
    deployment
  ]
}

output appConfigurationEndpoint string? = shared ? appConfiguration!.outputs.endpoint : null
output logAnalyticsWorkspaceId string? = appsAndMonitoring ? monitor!.outputs.logAnalyticsWorkspaceId : null
output containerAppEnvironmentId string? = appsAndMonitoring ? apps!.outputs.containerAppEnvironmentId : null
output containerRegistryName string? = appsAndMonitoring ? apps!.outputs.containerRegistryName : null
