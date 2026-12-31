targetScope = 'resourceGroup'

import { getAppConfigurationName, getAppConfigurationKeyValueName, getKeyVaultName, getServiceBusNamespace } from '../../../helpers/naming.bicep'

@allowed(['dev', 'pre', 'prod'])
@description('Environment name, used as the name suffix.')
param environment string

@allowed(['so'])
@description('Project name, shortened for resource naming.')
param projectName string

@description('Endpoint of the shared Communication Service.')
param communicationEndpoint string

@description('Sender address for the shared Communication Service.')
param communicationSenderAddress string

@description('Content type used to mark App Configuration values as Key Vault references.')
var keyVaultReferenceContentType = 'application/vnd.microsoft.appconfig.keyvaultref+json;charset=utf-8'

resource keyVault 'Microsoft.KeyVault/vaults@2023-07-01' existing = {
  name: getKeyVaultName(subscription().id, projectName, environment)
}

@description('Shared App Configuration settings. Secret entries reference Key Vault without storing secret contents.')
var settings = [
  {
    key: 'Logging:ApplicationInsights:LogLevel:Default'
    value: 'Information'
    source: 'value'
  }
  {
    key: 'Logging:LogLevel:Default'
    value: 'Information'
    source: 'value'
  }
  {
    key: 'Logging:LogLevel:Microsoft.Hosting.Lifetime'
    value: 'Information'
    source: 'value'
  }
  {
    key: 'Messaging:ServiceBus:FullyQualifiedNamespace'
    value: getServiceBusNamespace(subscription().id, projectName, environment)
    source: 'value'
  }
  {
    key: 'Agents:Claude:ApiKey'
    value: 'Agents--Claude--ApiKey'
    source: 'secret'
  }
  {
    key: 'Agents:Claude:BaseUrl'
    value: 'https://api.anthropic.com/'
    source: 'value'
  }
  {
    key: 'Agents:Claude:MaxTokens'
    value: '4096'
    source: 'value'
  }
  {
    key: 'Agents:Claude:Model'
    value: 'claude-sonnet-5-5'
    source: 'value'
  }
  {
    key: 'Agents:Gemini:ApiKey'
    value: 'Agents--Gemini--ApiKey'
    source: 'secret'
  }
  {
    key: 'Agents:Gemini:BaseUrl'
    value: 'https://generativelanguage.googleapis.com/'
    source: 'value'
  }
  {
    key: 'Agents:Gemini:Model'
    value: 'gemini-3.5-flash-lite'
    source: 'value'
  }
  {
    key: 'Agents:Gpt:ApiKey'
    value: 'Agents--Gpt--ApiKey'
    source: 'secret'
  }
  {
    key: 'Agents:Gpt:Model'
    value: 'gpt-4.1-mini'
    source: 'value'
  }
  {
    key: 'Agents:TimeoutSeconds'
    value: '30'
    source: 'value'
  }
  {
    key: 'Communication:Email:Endpoint'
    value: communicationEndpoint
    source: 'value'
  }
  {
    key: 'Communication:Email:SenderAddress'
    value: communicationSenderAddress
    source: 'value'
  }
]

resource appConfiguration 'Microsoft.AppConfiguration/configurationStores@2024-05-01' existing = {
  name: getAppConfigurationName(subscription().id, projectName, environment)
}

resource keyValues 'Microsoft.AppConfiguration/configurationStores/keyValues@2024-05-01' = [for setting in settings: {
  parent: appConfiguration
  name: getAppConfigurationKeyValueName(setting.key)
  properties: {
    value: setting.source == 'secret' ? string({ uri: uri(keyVault.properties.vaultUri, 'secrets/${setting.value}') }) : setting.value
    contentType: setting.source == 'secret' ? keyVaultReferenceContentType : null
  }
}]
