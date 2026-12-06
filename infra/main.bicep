// World Music Survey on Azure, using each service's free offer:
//   Static Web Apps (Free)  -> the Angular app
//   App Service (F1)        -> the ASP.NET Core API
//   Azure SQL (serverless, free offer) -> the database
// Nothing here is deployed until someone runs it. See docs/azure.md.

targetScope = 'resourceGroup'

@description('Short lowercase name that makes every resource name unique, e.g. "wmsbasil".')
@minLength(3)
@maxLength(16)
param namePrefix string

@description('Region for the API and database. Static Web Apps uses staticSiteLocation.')
param location string = resourceGroup().location

@description('Static Web Apps is available in a few regions only.')
@allowed(['westus2', 'centralus', 'eastus2', 'westeurope', 'eastasia'])
param staticSiteLocation string = 'eastus2'

@description('SQL administrator login.')
param sqlAdminLogin string = 'wmsadmin'

@secure()
@description('SQL administrator password. Pass it at deploy time; never commit it.')
param sqlAdminPassword string

var sqlServerName = '${namePrefix}-sql'
var databaseName = 'WorldMusicSurvey'
var apiName = '${namePrefix}-api'
var webName = '${namePrefix}-web'

resource sqlServer 'Microsoft.Sql/servers@2023-08-01' = {
  name: sqlServerName
  location: location
  properties: {
    administratorLogin: sqlAdminLogin
    administratorLoginPassword: sqlAdminPassword
    minimalTlsVersion: '1.2'
    publicNetworkAccess: 'Enabled'
  }
}

// Lets Azure-hosted services (the API) connect. The deploy workflow adds and removes a
// temporary rule for its own runner when it loads data.
resource allowAzureServices 'Microsoft.Sql/servers/firewallRules@2023-08-01' = {
  parent: sqlServer
  name: 'AllowAzureServices'
  properties: {
    startIpAddress: '0.0.0.0'
    endIpAddress: '0.0.0.0'
  }
}

resource database 'Microsoft.Sql/servers/databases@2023-08-01' = {
  parent: sqlServer
  name: databaseName
  location: location
  sku: {
    name: 'GP_S_Gen5_1'
    tier: 'GeneralPurpose'
  }
  properties: {
    autoPauseDelay: 60
    minCapacity: json('0.5')
    useFreeLimit: true
    freeLimitExhaustionBehavior: 'AutoPause' // stop at the free limit instead of billing
  }
}

resource plan 'Microsoft.Web/serverfarms@2023-12-01' = {
  name: '${namePrefix}-plan'
  location: location
  kind: 'linux'
  sku: {
    name: 'F1'
    tier: 'Free'
  }
  properties: {
    reserved: true
  }
}

resource staticSite 'Microsoft.Web/staticSites@2023-12-01' = {
  name: webName
  location: staticSiteLocation
  sku: {
    name: 'Free'
    tier: 'Free'
  }
  properties: {}
}

resource api 'Microsoft.Web/sites@2023-12-01' = {
  name: apiName
  location: location
  kind: 'app,linux'
  properties: {
    serverFarmId: plan.id
    httpsOnly: true
    siteConfig: {
      linuxFxVersion: 'DOTNETCORE|10.0'
      minTlsVersion: '1.2'
      ftpsState: 'Disabled'
      http20Enabled: true
      appSettings: [
        {
          name: 'ASPNETCORE_ENVIRONMENT'
          value: 'Production'
        }
        {
          // Only the deployed web app may call the API from a browser.
          name: 'Cors__Origins__0'
          value: 'https://${staticSite.properties.defaultHostname}'
        }
      ]
      connectionStrings: [
        {
          name: 'Survey'
          type: 'SQLAzure'
          connectionString: 'Server=tcp:${sqlServer.properties.fullyQualifiedDomainName},1433;Initial Catalog=${databaseName};User ID=${sqlAdminLogin};Password=${sqlAdminPassword};Encrypt=True;TrustServerCertificate=False;Connection Timeout=60'
        }
      ]
    }
  }
}

output apiUrl string = 'https://${api.properties.defaultHostName}'
output webUrl string = 'https://${staticSite.properties.defaultHostname}'
output sqlServerName string = sqlServer.name
output databaseName string = database.name
output apiAppName string = api.name
output staticSiteName string = staticSite.name
