# Deploying to Azure

Nothing in this repo creates Azure resources by itself. The steps below are yours to run,
and `infra/main.bicep` is written to stay on each service's free offer.

| Piece | Azure service | Plan |
|---|---|---|
| Angular app | Static Web Apps | Free |
| API | App Service (Linux, .NET 10) | F1 (free) |
| Database | Azure SQL, serverless | The free offer: stops at the monthly free limit (`AutoPause`) instead of billing |

Check the current limits on Azure's pricing pages before you deploy, and put a budget alert
on the subscription. The SQL free offer is limited to one database per subscription.

## One-time set-up

1. **Create the resources.** From a terminal with the Azure CLI installed and signed in:

   ```powershell
   az group create --name wms-rg --location eastus2
   ```

   ```powershell
   az deployment group create --resource-group wms-rg --template-file infra/main.bicep --parameters namePrefix=<your-prefix>
   ```

   The command asks for `sqlAdminPassword`. Use a long random one and keep it in your
   password manager. The template prints the API, web and SQL names.

   To preview without creating anything, run the same command with `what-if` in place of
   `create`.

2. **Let GitHub sign in without a password** (OpenID Connect). Create an app registration
   with a federated credential for `repo:devbasilmartin/world-music-survey:ref:refs/heads/main`,
   and give it the *Contributor* role on `wms-rg`.

3. **Add these to the repository** (Settings → Secrets and variables → Actions):

   | Kind | Name | Value |
   |---|---|---|
   | Secret | `AZURE_CLIENT_ID`, `AZURE_TENANT_ID`, `AZURE_SUBSCRIPTION_ID` | From the app registration |
   | Secret | `AZURE_SQL_CONNECTION_STRING` | `Server=tcp:<sql server>.database.windows.net,1433;Initial Catalog=WorldMusicSurvey;User ID=wmsadmin;Password=<password>;Encrypt=True` |
   | Secret | `AZURE_STATIC_WEB_APPS_API_TOKEN` | The Static Web App's deployment token (Portal → the app → Manage deployment token) |
   | Variable | `AZURE_API_APP`, `AZURE_SQL_SERVER`, `AZURE_RESOURCE_GROUP` | The names the template printed, and `wms-rg` |
   | Variable | `API_BASE_URL` | The template's `apiUrl` output |

4. **Run it.** Actions → *deploy* → Run workflow. It publishes the API, loads the database
   (migrations and `survey/tracks.json`, safe to re-run) and deploys the web app.

5. **Add the live link and a screenshot to the README** (roadmap step 6).

## How the pieces connect

- The web app is built with `API_BASE_URL` written into `environment.ts` at build time.
- The API's connection string comes from the App Service's connection settings, and the
  only browser origin it accepts (`Cors__Origins__0`) is the Static Web App's address.
- The workflow opens the SQL firewall for its own runner while it loads data, then closes it.

## Known limits

- SQL authentication with an administrator password is the simplest setup that works on the
  free offer. Moving the API to a managed identity is a good later hardening step.
- The free API plan sleeps when idle, and the free database pauses, so the first request
  after a quiet spell can take around a minute.
- The Bicep template has been compiled in CI but never deployed, so expect to fix small
  things on the first real run.
