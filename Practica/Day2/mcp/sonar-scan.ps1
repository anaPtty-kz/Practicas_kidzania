param(
    [string]$ProjectKey = $env:SONAR_PROJECT_KEY,
    [string]$SonarHostUrl = $env:SONAR_HOST_URL,
    [string]$SonarToken = $env:SONAR_TOKEN,
    [string]$SolutionPath = "Kidzania.Copilot.Workshop.sln"
)

$ErrorActionPreference = "Stop"

if ([string]::IsNullOrWhiteSpace($ProjectKey)) {
    throw "SONAR_PROJECT_KEY no configurado."
}

if ([string]::IsNullOrWhiteSpace($SonarHostUrl)) {
    throw "SONAR_HOST_URL no configurado."
}

if ([string]::IsNullOrWhiteSpace($SonarToken) -or $SonarToken -eq "replace_me") {
    throw "SONAR_TOKEN no configurado. Genera un token en SonarQube y cargalo antes de ejecutar este script."
}

# Asegura que la herramienta exista (instalada globalmente)
dotnet tool update --global dotnet-sonarscanner | Out-Null

Write-Host "Iniciando analisis SonarQube..." -ForegroundColor Cyan

dotnet sonarscanner begin /k:"$ProjectKey" /d:sonar.host.url="$SonarHostUrl" /d:sonar.token="$SonarToken"
dotnet build $SolutionPath
dotnet test $SolutionPath --no-build
dotnet sonarscanner end /d:sonar.token="$SonarToken"

Write-Host "Analisis completado. Revisa resultados en $SonarHostUrl" -ForegroundColor Green
