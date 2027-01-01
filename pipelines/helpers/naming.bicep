func getUniqueSuffix(subscriptionId string, projectName string, environment string) string =>
  uniqueString(subscriptionId, projectName, environment)

@export()
func getSharedName(projectName string, environment string) string =>
  'rg-${projectName}-shared-${environment}'

@export()
func getAppsName(projectName string, environment string) string =>
  'rg-${projectName}-apps-${environment}'

@export()
func getMonitorName(projectName string, environment string) string =>
  'rg-${projectName}-monitor-${environment}'

@export()
func getServiceBusName(subscriptionId string, projectName string, environment string) string =>
  'sb-${projectName}-${environment}-${getUniqueSuffix(subscriptionId, projectName, environment)}'

@export()
func getServiceBusNamespace(subscriptionId string, projectName string, environment string) string =>
  '${getServiceBusName(subscriptionId, projectName, environment)}.servicebus.windows.net'

@export()
func getServiceBusTopicName(projectName string, topicName string) string =>
  'sbt-${projectName}-${topicName}'

@export()
func getServiceBusSubscriptionName(projectName string, topicName string, subscriptionName string) string =>
  'sbts-${projectName}-${topicName}-${subscriptionName}'

@export()
func getKeyVaultName(subscriptionId string, projectName string, environment string) string =>
  'kv-${projectName}-${environment}-${getUniqueSuffix(subscriptionId, projectName, environment)}'

@export()
func getAppConfigurationName(subscriptionId string, projectName string, environment string) string =>
  'ac-${projectName}-${environment}-${getUniqueSuffix(subscriptionId, projectName, environment)}'

@export()
func getAppConfigurationKeyValueName(key string) string =>
  replace(replace(uriComponent(key), '~', '~7E'), '%', '~')

@export()
func getEmailServiceName(subscriptionId string, projectName string, environment string) string =>
  'ecs-${projectName}-${environment}-${getUniqueSuffix(subscriptionId, projectName, environment)}'

@export()
func getCommunicationServiceName(subscriptionId string, projectName string, environment string) string =>
  'acs-${projectName}-${environment}-${getUniqueSuffix(subscriptionId, projectName, environment)}'

@export()
func getLogAnalyticsWorkspaceName(projectName string, environment string) string =>
  'law-${projectName}-${environment}'

@export()
func getApplicationInsightsName(projectName string, environment string) string =>
  'ai-${projectName}-${environment}'

@export()
func getContainerRegistryName(subscriptionId string, projectName string, environment string) string =>
  'acr${projectName}${environment}${substring(getUniqueSuffix(subscriptionId, projectName, environment), 0, 5)}'

@export()
func getContainerAppEnvironmentName(projectName string, environment string) string =>
  'cae-${projectName}-${environment}'

@export()
func getManagedIdentityName(projectName string, serviceName string, environment string) string =>
  'mi-${projectName}-${toLower(serviceName)}-${environment}'

@export()
func getContainerAppName(projectName string, serviceName string, environment string) string =>
  'ca-${projectName}-${toLower(serviceName)}-${environment}'

@export()
func getApiServiceConfigurationKey(serviceName string) string =>
  'Services:${serviceName}:BaseUrl'

@export()
func getInternalContainerAppUrl(projectName string, serviceName string, environment string, defaultDomain string) string =>
  'https://${getContainerAppName(projectName, serviceName, environment)}.internal.${defaultDomain}'

@export()
func getContainerName(projectName string, serviceName string) string =>
  '${projectName}-${toLower(serviceName)}-container'

@export()
func getContainerRegistryServer(subscriptionId string, projectName string, environment string) string =>
  '${getContainerRegistryName(subscriptionId, projectName, environment)}.azurecr.io'

@export()
func getServiceRbacDeploymentName(serviceName string) string =>
  'cicd-rbac-${serviceName}'

@export()
func getServiceSharedDeploymentName(serviceName string) string =>
  'cicd-shared-${serviceName}'

@export()
func getServiceAppsDeploymentName(serviceName string) string =>
  'cicd-apps-${serviceName}'
