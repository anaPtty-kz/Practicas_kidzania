param(
    [Parameter(Mandatory = $true)]
    [string]$Repo,

    [Parameter(Mandatory = $true)]
    [string]$Head,

    [string]$Base = "main",
    [string]$Title = "",
    [string]$BodyFile = "",
    [switch]$DryRun
)

$ErrorActionPreference = 'Stop'

function Assert-Command($Name) {
    if (-not (Get-Command $Name -ErrorAction SilentlyContinue)) {
        throw "No se encontro el comando '$Name'. Instala GitHub CLI (gh)."
    }
}

function Assert-RemoteBranch($RepoName, $BranchName) {
    try {
        gh api "repos/$RepoName/branches/$BranchName" | Out-Null
    }
    catch {
        throw "La rama remota '$BranchName' no existe en '$RepoName'. Hace push primero y volve a ejecutar."
    }
}

Assert-Command -Name "gh"

$auth = gh auth status 2>&1 | Out-String
if ($LASTEXITCODE -ne 0) {
    throw "gh no esta autenticado. Ejecuta: gh auth login"
}

Assert-RemoteBranch -RepoName $Repo -BranchName $Base
Assert-RemoteBranch -RepoName $Repo -BranchName $Head

if ([string]::IsNullOrWhiteSpace($Title)) {
    $Title = "PR: $Head -> $Base"
}

$bodyArgs = @()
if (-not [string]::IsNullOrWhiteSpace($BodyFile)) {
    if (-not (Test-Path $BodyFile)) {
        throw "No existe el archivo de body: $BodyFile"
    }
    $bodyArgs = @("--body-file", $BodyFile)
}

$cmdArgs = @(
    "pr", "create",
    "-R", $Repo,
    "-B", $Base,
    "-H", $Head,
    "-t", $Title
) + $bodyArgs

if ($DryRun) {
    Write-Host "DRY RUN > gh $($cmdArgs -join ' ')"
    exit 0
}

$prUrl = gh @cmdArgs
if ($LASTEXITCODE -ne 0) {
    throw "No se pudo crear el PR. Revisa permisos, ramas y autenticacion."
}

Write-Host "PR creado correctamente:"
Write-Host $prUrl
