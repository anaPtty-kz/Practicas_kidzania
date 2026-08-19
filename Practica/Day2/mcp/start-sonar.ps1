$ErrorActionPreference = "Stop"

$composeFile = "Practica/Day2/mcp/docker-compose.sonar.yml"

docker compose -f $composeFile up -d

Write-Host "SonarQube iniciado. Verifica estado con:" -ForegroundColor Green
Write-Host "  docker compose -f $composeFile ps"
Write-Host "URL: http://localhost:9000 (usuario inicial: admin / admin)"
