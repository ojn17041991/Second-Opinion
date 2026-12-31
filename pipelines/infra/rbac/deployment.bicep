targetScope = 'resourceGroup'

import { getAppConfigurationName } from '../../helpers/naming.bicep'

@allowed(['dev', 'pre', 'prod'])
@description('Environment name, used as the name suffix.')
param environment string

@allowed(['so'])
@description('Project name, shortened for resource naming.')
param projectName string

@description('Role definition ID for App Configuration Data Owner.')
var appConfigurationDataOwnerRoleId = '5ae67dd6-50cb-40e7-96ff-dc2bfa4b606b'

@description('Principal ID of the identity performing the infrastructure deployment.')
var deploymentPrincipalId = deployer().objectId

resource appConfiguration 'Microsoft.AppConfiguration/configurationStores@2024-05-01' existing = {
  name: getAppConfigurationName(subscription().id, projectName, environment)
}

resource appConfigurationDeploymentRoleAssignment 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(appConfiguration.id, deploymentPrincipalId, appConfigurationDataOwnerRoleId)
  scope: appConfiguration
  properties: {
    roleDefinitionId: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', appConfigurationDataOwnerRoleId)
    principalId: deploymentPrincipalId
    principalType: 'ServicePrincipal'
  }
}
