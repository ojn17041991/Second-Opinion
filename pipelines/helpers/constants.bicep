@export()
@description('Name of the Azure-managed email domain (*.azurecomm.net). Fixed by the service.')
var azureManagedDomainName = 'AzureManagedDomain'

@export()
@description('Sender username used for outgoing email.')
var senderUsername = 'DoNotReply'
