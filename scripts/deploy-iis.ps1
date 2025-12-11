param(
  [Parameter(Mandatory=$true)][string]$PublishDir,
  [Parameter(Mandatory=$true)][string]$SitePath,
  [Parameter(Mandatory=$true)][string]$SiteName,
  [Parameter(Mandatory=$true)][string]$AppPool,
  [Parameter(Mandatory=$true)][string]$BackupDir,
  [int]$KeepBackups = 5
)

function Log { param($m) Write-Host "$(Get-Date -Format o) - $m" }

Log "Starting IIS deployment"
if (-not (Test-Path $PublishDir)) { throw "PublishDir not found: $PublishDir" }
if (-not (Test-Path $SitePath)) { throw "SitePath not found: $SitePath" }

Import-Module WebAdministration -ErrorAction Stop

# Ensure backup dir exists
$timestamp = (Get-Date).ToString('yyyyMMdd-HHmmss')
$releaseBackup = Join-Path $BackupDir $timestamp
New-Item -ItemType Directory -Force -Path $releaseBackup | Out-Null

Log "Backing up current site content from '$SitePath' to '$releaseBackup'"
# Copy current content to backup (exclude backup folder if it's inside site)
$absBackupDir = (Resolve-Path -Path $BackupDir -ErrorAction SilentlyContinue).ProviderPath
Get-ChildItem -Path $SitePath -Force | Where-Object {
  if ($absBackupDir) { -not ($_.FullName.StartsWith($absBackupDir)) } else { $true }
} | ForEach-Object {
  $target = Join-Path $releaseBackup $_.Name
  if ($_.PSIsContainer) { Copy-Item -Path $_.FullName -Destination $target -Recurse -Force -ErrorAction Stop }
  else { Copy-Item -Path $_.FullName -Destination $target -Force -ErrorAction Stop }
}

# Stop App Pool
Log "Stopping app pool '$AppPool'"
Try {
  Stop-WebAppPool -Name $AppPool -ErrorAction Stop
} Catch {
  Log "Warning: Could not stop app pool '$AppPool' - $_"
}

# Deploy using robocopy (robust for Windows)
$robocopy = Join-Path $env:windir 'System32\Robocopy.exe'
if (-not (Test-Path $robocopy)) { throw "Robocopy not found at $robocopy" }

Log "Deploying files from '$PublishDir' to '$SitePath' with robocopy"
& $robocopy $PublishDir $SitePath /MIR /COPY:DAT /R:2 /W:2 | Out-Host
$rc = $LASTEXITCODE
if ($rc -ge 8) { throw "Robocopy failed with exit code $rc" }

# Start App Pool
Log "Starting app pool '$AppPool'"
Try {
  Start-WebAppPool -Name $AppPool -ErrorAction Stop
} Catch {
  Log "Warning: Could not start app pool '$AppPool' - $_"
}

# Clean old backups
Log "Cleaning old backups, keep $KeepBackups"
if (Test-Path $BackupDir) {
  $dirs = Get-ChildItem -Path $BackupDir -Directory | Sort-Object Name -Descending
  $toRemove = $dirs | Select-Object -Skip $KeepBackups
  foreach ($d in $toRemove) {
    Log "Removing old backup $($d.FullName)"
    Remove-Item -Path $d.FullName -Recurse -Force -ErrorAction SilentlyContinue
  }
}

Log "Deployment finished successfully"