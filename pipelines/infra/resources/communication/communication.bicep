targetScope = 'resourceGroup'

import { getEmailServiceName, getCommunicationServiceName } from '../../../helpers/naming.bicep'

@allowed(['dev', 'pre', 'prod'])
@description('Environment name, used as the name suffix.')
param environment string

@allowed(['so'])
@description('Project name, shortened for resource naming.')
param projectName string

@description('Data residency location for Communication Services and Email resources.')
param dataLocation string = 'UK'

@description('Name of the Azure-managed email domain (*.azurecomm.net). Fixed by the service.')
var azureManagedDomainName = 'AzureManagedDomain'

@description('Sender username used for outgoing email.')
var senderUsername = 'DoNotReply'

resource emailService 'Microsoft.Communication/emailServices@2023-04-01' = {
  name: getEmailServiceName(subscription().id, projectName, environment)
  location: 'global'
  properties: {
    dataLocation: dataLocation
  }
}

resource azureManagedDomain 'Microsoft.Communication/emailServices/domains@2023-04-01' = {
  parent: emailService
  name: azureManagedDomainName
  location: 'global'
  properties: {
    domainManagement: 'AzureManaged'
    userEngagementTracking: 'Disabled'
  }
}

resource senderUsernameResource 'Microsoft.Communication/emailServices/domains/senderUsernames@2023-04-01' = {
  parent: azureManagedDomain
  name: senderUsername
  properties: {
    username: senderUsername
    displayName: 'Second Opinion'
  }
}

resource communicationService 'Microsoft.Communication/communicationServices@2023-04-01' = {
  name: getCommunicationServiceName(subscription().id, projectName, environment)
  location: 'global'
  properties: {
    dataLocation: dataLocation
    linkedDomains: [
      azureManagedDomain.id
    ]
  }
}

output endpoint string = 'https://${communicationService.properties.hostName}'
output senderAddress string = '${senderUsername}@${azureManagedDomain.properties.fromSenderDomain}'
