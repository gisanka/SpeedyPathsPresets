param(
    [Parameter(Mandatory)]
    [ValidateSet('Debug','Release')]
    [string]$Target,

    [Parameter(Mandatory)]
    [string]$TargetPath,

    [Parameter(Mandatory)]
    [string]$TargetAssembly,

    [string]$ValheimPath = "",

    [Parameter(Mandatory)]
    [string]$ProjectPath,

    [string]$DeployPath = ""
)

$ErrorActionPreference = 'Stop'

function Assert-Path([string]$Path, [string]$Description) {
    if ([string]::IsNullOrWhiteSpace($Path) -or !(Test-Path -LiteralPath $Path)) {
        throw "$Description is missing: $Path"
    }
}

$name = [System.IO.Path]::GetFileNameWithoutExtension($TargetAssembly)
$assemblyPath = Join-Path $TargetPath $TargetAssembly

try {
    Assert-Path $TargetPath 'Build output folder'
    Assert-Path $assemblyPath 'Built plugin assembly'

    Write-Host "Publishing $name ($Target) from $TargetPath"

    if ($Target -eq 'Debug') {
        if ([string]::IsNullOrWhiteSpace($DeployPath)) {
            if ([string]::IsNullOrWhiteSpace($ValheimPath)) {
                throw 'Debug deployment needs MOD_DEPLOYPATH or VALHEIM_INSTALL.'
            }
            $DeployPath = Join-Path $ValheimPath 'BepInEx\plugins'
        }

        $pluginPath = Join-Path $DeployPath $name
        New-Item -ItemType Directory -Path $pluginPath -Force | Out-Null
        Copy-Item -LiteralPath $assemblyPath -Destination $pluginPath -Force

        $pdbPath = Join-Path $TargetPath "$name.pdb"
        if (Test-Path -LiteralPath $pdbPath) {
            Copy-Item -LiteralPath $pdbPath -Destination $pluginPath -Force
        }

        Write-Host "Deployed to $pluginPath"
        exit 0
    }

    # Release packaging deliberately has no dependency on a Valheim installation,
    # deploy profile, or the legacy pdb2mdb toolchain.
    $packagePath = Join-Path $ProjectPath 'Package'
    Assert-Path $packagePath 'Thunderstore Package folder'

    $pluginsPath = Join-Path $packagePath 'plugins'
    if (Test-Path -LiteralPath $pluginsPath) {
        Remove-Item -LiteralPath $pluginsPath -Recurse -Force
    }
    New-Item -ItemType Directory -Path $pluginsPath -Force | Out-Null
    Copy-Item -LiteralPath $assemblyPath -Destination (Join-Path $pluginsPath $TargetAssembly) -Force

    $readmePath = Join-Path $ProjectPath 'README.md'
    if (Test-Path -LiteralPath $readmePath) {
        Copy-Item -LiteralPath $readmePath -Destination (Join-Path $packagePath 'README.md') -Force
    }

    $zipPath = Join-Path $TargetPath "$name.zip"
    if (Test-Path -LiteralPath $zipPath) {
        Remove-Item -LiteralPath $zipPath -Force
    }

    Compress-Archive -Path (Join-Path $packagePath '*') -DestinationPath $zipPath -Force
    Write-Host "Package created: $zipPath"
    exit 0
}
catch {
    Write-Error $_
    exit 1
}
