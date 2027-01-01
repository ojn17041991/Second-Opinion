targetScope = 'resourceGroup'

import { getKeyVaultName, getAppConfigurationName, getServiceBusName, getCommunicationServiceName } from '../../../helpers/naming.bicep'
import { keyVaultSecretsUserRoleId, appConfigurationDataReaderRoleId, serviceBusDataSenderRoleId, serviceBusDataReceiverRoleId, communicationEmailServiceOwnerRoleId } from '../../../helpers/constants.bicep'

@allowed(['pre', 'prod'])
@description('Environment name, used as the name suffix.')
param environment string

@allowed(['so'])
@description('Project name, shortened for resource naming.')
param projectName string

@description('Principal ID of the service managed identity.')
param principalId string

@allowed(['api', 'worker'])
@description('Type of service being deployed.')
param serviceType string

resource keyVault 'Microsoft.KeyVault/vaults@2023-07-01' existing = {
  name: getKeyVaultName(subscription().id, projectName, environment)
}

resource keyVaultSecretsUserRoleAssignment 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(keyVault.id, principalId, keyVaultSecretsUserRoleId)
  scope: keyVault
  properties: {
    roleDefinitionId: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', keyVaultSecretsUserRoleId)
    principalId: principalId
    principalType: 'ServicePrincipal'
  }
}

resource appConfiguration 'Microsoft.AppConfiguration/configurationStores@2024-05-01' existing = {
  name: getAppConfigurationName(subscription().id, projectName, environment)
}

resource appConfigurationDataReaderRoleAssignment 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(appConfiguration.id, principalId, appConfigurationDataReaderRoleId)
  scope: appConfiguration
  properties: {
    roleDefinitionId: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', appConfigurationDataReaderRoleId)
    principalId: principalId
    principalType: 'ServicePrincipal'
  }
}

resource serviceBusNamespace 'Microsoft.ServiceBus/namespaces@2024-01-01' existing = {
  name: getServiceBusName(subscription().id, projectName, environment)
}

resource serviceBusDataSenderRoleAssignment 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(serviceBusNamespace.id, principalId, serviceBusDataSenderRoleId)
  scope: serviceBusNamespace
  properties: {
    roleDefinitionId: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', serviceBusDataSenderRoleId)
    principalId: principalId
    principalType: 'ServicePrincipal'
  }
}

resource serviceBusDataReceiverRoleAssignment 'Microsoft.Authorization/roleAssignments@2022-04-01' = if (serviceType == 'worker') {
  name: guid(serviceBusNamespace.id, principalId, serviceBusDataReceiverRoleId)
  scope: serviceBusNamespace
  properties: {
    roleDefinitionId: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', serviceBusDataReceiverRoleId)
    principalId: principalId
    principalType: 'ServicePrincipal'
  }
}

resource communicationService 'Microsoft.Communication/communicationServices@2023-04-01' existing = {
  name: getCommunicationServiceName(subscription().id, projectName, environment)
}

resource communicationEmailServiceOwnerRoleAssignment 'Microsoft.Authorization/roleAssignments@2022-04-01' = if (serviceType == 'worker') {
  name: guid(communicationService.id, principalId, communicationEmailServiceOwnerRoleId)
  scope: communicationService
  properties: {
    roleDefinitionId: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', communicationEmailServiceOwnerRoleId)
    principalId: principalId
    principalType: 'ServicePrincipal'
  }
}
