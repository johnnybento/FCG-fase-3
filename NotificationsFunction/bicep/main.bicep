@description('Location for all resources')
param location string = resourceGroup().location

@description('Function App name')
param functionAppName string = 'fcg-notifications-function'

@description('Storage account name')
param storageAccountName string = 'fcgnotificationsstorage'

@description('RabbitMQ host (use CloudAMQP URL for production)')
param rabbitMqHost string

@secure()
param rabbitMqUsername string = 'guest'

@secure()
param rabbitMqPassword string = 'guest'

resource storageAccount 'Microsoft.Storage/storageAccounts@2023-01-01' existing = {
  name: storageAccountName
}

resource appServicePlan 'Microsoft.Web/serverfarms@2023-01-01' = {
  name: '${functionAppName}-plan'
  location: location
  sku: {
    name: 'Y1'
    tier: 'Dynamic'
  }
  properties: {
    reserved: true
  }
}

resource functionApp 'Microsoft.Web/sites@2023-01-01' = {
  name: functionAppName
  location: location
  kind: 'functionapp,linux'
  properties: {
    serverFarmId: appServicePlan.id
    siteConfig: {
      linuxFxVersion: 'DOTNET-ISOLATED|8.0'
      appSettings: [
        {
          name: 'AzureWebJobsStorage'
          value: 'DefaultEndpointsProtocol=https;AccountName=${storageAccount.name};AccountKey=${storageAccount.listKeys().keys[0].value};EndpointSuffix=core.windows.net'
        }
        {
          name: 'FUNCTIONS_EXTENSION_VERSION'
          value: '~4'
        }
        {
          name: 'FUNCTIONS_WORKER_RUNTIME'
          value: 'dotnet-isolated'
        }
        {
          name: 'RabbitMQ:Host'
          value: rabbitMqHost
        }
        {
          name: 'RabbitMQ:Username'
          value: rabbitMqUsername
        }
        {
          name: 'RabbitMQ:Password'
          value: rabbitMqPassword
        }
        {
          name: 'RabbitMQ:VirtualHost'
          value: '/'
        }
      ]
    }
  }
}

output functionAppUrl string = 'https://${functionApp.properties.defaultHostName}'
