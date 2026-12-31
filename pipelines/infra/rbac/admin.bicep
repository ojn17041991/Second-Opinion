targetScope = 'resourceGroup'

import { getKeyVaultName, getAppConfigurationName, getServiceBusName, getCommunicationServiceName } from '../../helpers/naming.bicep'

@allowed(['dev', 'pre', 'prod'])
@description('Environment name, used as the name suffix.')
param environment string

@allowed(['so'])
@description('Project name, shortened for resource naming.')
param projectName string

@description('Principal ID (user or service principal) for admin access.')
param adminPrincipalId string

@description('Array of role assignments for admin access to shared resources.')
param serviceBusAdminAssignments array

@description('Role definition ID for Key Vault Secrets Officer.')
var secretsOfficerRoleId = 'b86a8fe4-44ce-4948-aee5-eccb2c155cd7'

@description('Role definition ID for App Configuration Data Owner.')
var appConfigurationDataOwnerRoleId = '5ae67dd6-50cb-40e7-96ff-dc2bfa4b606b'

@description('Role definition ID for Communication and Email Service Owner.')
var communicationEmailServiceOwnerRoleId = '09976791-48a7-449e-bb21-39d1a415f350'

resource keyVault 'Microsoft.KeyVault/vaults@2023-07-01' existing = {
  name: getKeyVaultName(subscription().id, projectName, environment)
}

resource keyVaultSecretsOfficerRoleAssignment 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(keyVault.id, adminPrincipalId, secretsOfficerRoleId)
  scope: keyVault
  properties: {
    roleDefinitionId: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', secretsOfficerRoleId)
    principalId: adminPrincipalId
    principalType: 'User'
  }
}

resource appConfiguration 'Microsoft.AppConfiguration/configurationStores@2024-05-01' existing = {
  name: getAppConfigurationName(subscription().id, projectName, environment)
}

resource appConfigurationAdminRoleAssignment 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(appConfiguration.id, adminPrincipalId, appConfigurationDataOwnerRoleId)
  scope: appConfiguration
  properties: {
    roleDefinitionId: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', appConfigurationDataOwnerRoleId)
    principalId: adminPrincipalId
    principalType: 'User'
  }
}

resource serviceBusNamespace 'Microsoft.ServiceBus/namespaces@2024-01-01' existing = {
  name: getServiceBusName(subscription().id, projectName, environment)
}

resource communicationService 'Microsoft.Communication/communicationServices@2023-04-01' existing = {
  name: getCommunicationServiceName(subscription().id, projectName, environment)
}

resource communicationEmailServiceOwnerRoleAssignment 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(communicationService.id, adminPrincipalId, communicationEmailServiceOwnerRoleId)
  scope: communicationService
  properties: {
    roleDefinitionId: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', communicationEmailServiceOwnerRoleId)
    principalId: adminPrincipalId
    principalType: 'User'
  }
}

resource serviceBusAdminRoleAssignments 'Microsoft.Authorization/roleAssignments@2022-04-01' = [
  for a in serviceBusAdminAssignments: {
	  name: guid(serviceBusNamespace.id, a.principalId, a.roleDefinitionId)
	  scope: serviceBusNamespace
	  properties: {
	    roleDefinitionId: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', a.roleDefinitionId)
	    principalId: a.principalId
	    principalType: 'User'
	  }
  }
]