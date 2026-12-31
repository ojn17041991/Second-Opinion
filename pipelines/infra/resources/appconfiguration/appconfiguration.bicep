targetScope = 'resourceGroup'

import { getAppConfigurationName } from '../../../helpers/naming.bicep'

@allowed(['dev', 'pre', 'prod'])
@description('Environment name, used as the name suffix.')
param environment string

@allowed(['so'])
@description('Project name, shortened for resource naming.')
param projectName string

resource appConfiguration 'Microsoft.AppConfiguration/configurationStores@2024-05-01' = {
  name: getAppConfigurationName(subscription().id, projectName, environment)
  location: resourceGroup().location
  sku: {
    name: 'standard'
  }
  properties: {
    disableLocalAuth: true
    dataPlaneProxy: {
      authenticationMode: 'Pass-through'
    }
  }
}

output endpoint string = appConfiguration.properties.endpoint
