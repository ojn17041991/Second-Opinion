targetScope = 'subscription'

import { getSharedName, getAppsName, getMonitorName } from '../../../helpers/naming.bicep'

@allowed(['dev', 'pre', 'prod'])
@description('Environment name, used as the name suffix.')
param environment string

@allowed(['so'])
@description('Project name, shortened for resource naming.')
param projectName string

@description('Whether to create the shared resource group.')
param shared bool

@description('Whether to create the application and monitoring resource groups.')
param appsAndMonitoring bool

@description('Predefined resource group names.')
var resourceGroupNames array = concat(
  shared ? [getSharedName(projectName, environment)] : [],
  appsAndMonitoring ? [getAppsName(projectName, environment), getMonitorName(projectName, environment)] : []
)

resource resourceGroups 'Microsoft.Resources/resourceGroups@2024-03-01' = [for resourceGroupName in resourceGroupNames: {
  name: resourceGroupName
  location: deployment().location
}]
