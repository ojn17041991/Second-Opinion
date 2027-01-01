@export()
@description('Name of the Azure-managed email domain (*.azurecomm.net). Fixed by the service.')
var azureManagedDomainName = 'AzureManagedDomain'

@export()
@description('Sender username used for outgoing email.')
var senderUsername = 'DoNotReply'

@export()
@description('Role definition ID for Key Vault Secrets Officer.')
var secretsOfficerRoleId = 'b86a8fe4-44ce-4948-aee5-eccb2c155cd7'

@export()
@description('Role definition ID for Key Vault Secrets User.')
var keyVaultSecretsUserRoleId = '4633458b-17de-408a-b874-0445c86b69e6'

@export()
@description('Role definition ID for App Configuration Data Owner.')
var appConfigurationDataOwnerRoleId = '5ae67dd6-50cb-40e7-96ff-dc2bfa4b606b'

@export()
@description('Role definition ID for App Configuration Data Reader.')
var appConfigurationDataReaderRoleId = '516239f1-63e1-4d78-a4de-a74fb236a071'

@export()
@description('Role definition ID for Service Bus Data Sender.')
var serviceBusDataSenderRoleId = '69a216fc-b8fb-44d8-bc22-1f3c2cd27a39'

@export()
@description('Role definition ID for Service Bus Data Receiver.')
var serviceBusDataReceiverRoleId = '4f6d3b9b-027b-4f4c-9142-0e5a2a2247e0'

@export()
@description('Role definition ID for Communication and Email Service Owner.')
var communicationEmailServiceOwnerRoleId = '09976791-48a7-449e-bb21-39d1a415f350'

@export()
@description('Role definition ID for ACR Pull.')
var acrPullRoleDefinitionId = '7f951dda-4ed3-4680-a7ca-43fe172d538d'

@export()
@description('Content type used to mark App Configuration values as Key Vault references.')
var keyVaultReferenceContentType = 'application/vnd.microsoft.appconfig.keyvaultref+json;charset=utf-8'

@export()
@description('Base URL of the Anthropic API.')
var anthropicBaseUrl = 'https://api.anthropic.com/'

@export()
@description('Base URL of the Google Generative Language API.')
var geminiBaseUrl = 'https://generativelanguage.googleapis.com/'

@export()
@description('Log retention period in days.')
var retentionInDays int = 30
