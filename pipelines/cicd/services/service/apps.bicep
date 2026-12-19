targetScope = 'resourceGroup'

import { getContainerRegistryName, getContainerAppName, getContainerName } from '../../../helpers/naming.bicep'

@allowed(['pre', 'prod'])
@description('Environment name, used as the name suffix.')
param environment string

@allowed(['so'])
@description('Project name, shortened for resource naming.')
param projectName string

@description('Name of the service to deploy.')
param serviceName string

@description('Whether the container app should have external ingress.')
param externalIngress bool = false

@description('Resource ID of the service managed identity.')
param managedIdentityId string

@description('Client ID of the service managed identity.')
param managedIdentityClientId string

@description('Resource ID of the Container App Environment.')
param containerAppEnvironmentId string

@secure()
@description('Connection string of the shared Application Insights component.')
param applicationInsightsConnectionString string

@description('Fully qualified namespace of the shared Service Bus.')
param serviceBusNamespace string

@description('URL of the shared Key Vault.')
param keyVaultUrl string

@description('Internal addresses of API services in the Container Apps environment.')
param apiServiceEnvironmentVariables {
  name: string
  value: string
}[]

@description('Container image tag to deploy.')
@minLength(1)
param tag string

@description('Container registry server FQDN.')
var containerRegistryServer string = '${getContainerRegistryName(subscription().id, projectName, environment)}.azurecr.io'

@description('Service name normalized to lowercase.')
var serviceNameNormalized = toLower(serviceName)

@description('Full container image reference with tag.')
var containerImage string = '${containerRegistryServer}/${serviceNameNormalized}:${tag}'

resource ca 'Microsoft.App/containerApps@2024-03-01' = {
  name: getContainerAppName(projectName, serviceName, environment)
  location: resourceGroup().location
  identity: {
    type: 'UserAssigned'
    userAssignedIdentities: {
      '${managedIdentityId}': {}
    }
  }
  properties: {
    managedEnvironmentId: containerAppEnvironmentId
    configuration: {
      ingress: {
        external: externalIngress
        targetPort: 8080
      }
      registries: [
        {
          server: containerRegistryServer
          identity: managedIdentityId
        }
      ]
      secrets: [
        {
          name: 'appinsights-connection-string'
          value: applicationInsightsConnectionString
        }
      ]
    }
    template: {
      containers: [
        {
          image: containerImage
          name: getContainerName(projectName, serviceName)
          env: concat([
            {
              name: 'Azure__ManagedIdentity__ClientId'
              value: managedIdentityClientId
            }
            {
              name: 'ApplicationInsights__ConnectionString'
              secretRef: 'appinsights-connection-string'
            }
            {
              name: 'Messaging__ServiceBus__FullyQualifiedNamespace'
              value: serviceBusNamespace
            }
            {
              name: 'Secrets__KeyVault__Url'
              value: keyVaultUrl
            }
          ], apiServiceEnvironmentVariables)
          resources: {
            cpu: 1
            memory: '2Gi'
          }
        }
      ]
      scale: {
        minReplicas: 0
        maxReplicas: 1
      }
    }
  }
}
