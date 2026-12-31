targetScope = 'resourceGroup'

import { getAppConfigurationName, getAppConfigurationKeyValueName, getApiServiceConfigurationKey, getInternalContainerAppUrl } from '../../../helpers/naming.bicep'

@allowed(['pre', 'prod'])
@description('Environment name, used as the name suffix.')
param environment string

@allowed(['so'])
@description('Project name, shortened for resource naming.')
param projectName string

@description('Names of internal API services to publish to App Configuration.')
param serviceNames string[]

@description('Default domain of the shared Container Apps environment.')
param containerAppEnvironmentDefaultDomain string

resource appConfiguration 'Microsoft.AppConfiguration/configurationStores@2024-05-01' existing = {
  name: getAppConfigurationName(subscription().id, projectName, environment)
}

resource serviceBaseUrls 'Microsoft.AppConfiguration/configurationStores/keyValues@2024-05-01' = [for serviceName in serviceNames: {
  parent: appConfiguration
  name: getAppConfigurationKeyValueName(getApiServiceConfigurationKey(serviceName))
  properties: {
    value: getInternalContainerAppUrl(projectName, serviceName, environment, containerAppEnvironmentDefaultDomain)
  }
}]
