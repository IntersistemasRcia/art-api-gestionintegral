# CONTRIBUTING.md

## Guidelines

This repository follows a CI/CD rule: any merge into the `desarrollo` branch must trigger an automated deployment to a target IIS server. The deployment pipeline is implemented with GitHub Actions and a self-hosted Windows runner installed on the IIS server.

Follow these rules when modifying deployment or CI files:

- Keep the workflow file at `.github/workflows/deploy-to-iis.yml`.
- Keep the PowerShell deployment helper at `scripts/deploy-iis.ps1`.
- All changes to the deployment pipeline (workflow or scripts) must be code-reviewed and merged to `desarrollo` only after approval.

## Required repository secrets and variables

Add the following repository secrets (Repository Settings > Secrets and variables > Actions > New repository secret):

- `RUNNER_LABEL` — label used for the self-hosted runner (recommended: `iis-deploy`).
- `SITE_NAME` — IIS site name to deploy to.
- `SITE_PATH` — Physical path of the IIS site on the server (e.g., `C:\inetpub\wwwroot\MySite`).
- `APP_POOL` — Name of the application pool to stop/start during deployment.

Note: If you use remote deployment (not self-hosted runner), additional secrets like `IIS_HOST`, `IIS_USER`, and `IIS_PASSWORD` will be required. The preferred and supported method for this repo is a self-hosted runner.

## Server preparation (self-hosted runner method)

1. Provision a Windows Server (Windows Server 2019/2022 or Windows 10/11) with IIS installed.
2. Install .NET 9 Hosting Bundle on the server so IIS can host the .NET applications.
3. Create the IIS site and application pool beforehand. Configure site physical path and permissions.
4. Install and configure GitHub Actions self-hosted runner:
   - On the server, create a folder for the runner, download the runner package from GitHub, and run the configuration as explained at https://docs.github.com/en/actions/hosting-your-own-runners/adding-self-hosted-runners.
   - Register the runner with a label (e.g., `iis-deploy`).
   - Ensure the runner service runs under an account with permissions to stop/start the app pool and write to the site folder.
5. Ensure PowerShell execution policy allows script execution (e.g., `Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope LocalMachine`).
6. (Optional) Configure Windows Defender / firewall rules to allow the runner application to operate.

## Workflow behavior

- Trigger: `push` events that merge into `desarrollo` (protected branch recommended).
- Actions: build the .NET 9 project, run `dotnet publish`, and execute `scripts/deploy-iis.ps1` on the self-hosted runner to copy files and restart the app pool.

## Rollback and backups

The deployment script makes a backup of the previous release into a timestamped directory inside the site folder before copying new files. For rollback, manually move the backup files to the site folder or extend the script to support an automated rollback.

## Troubleshooting

- If deployments fail with permission errors, verify the self-hosted runner service account has NTFS write permissions for `SITE_PATH` and rights to manage the app pool.
- If dotnet publish fails, verify that the .NET 9 SDK/runtime is installed on the runner and that the solution builds locally.

## Contacts

For deployment access and server setup, coordinate with the infra/ops team. Changes that alter the runner configuration or secret values must be communicated and approved.