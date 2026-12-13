@echo off
setlocal enabledelayedexpansion

set "PROJECT_NAME=HMS_Container"

echo === Build and push %PROJECT_NAME% ===
echo.
echo Select the target platform
echo   1) Azure Container Registry (Azure_AKS)
echo   2) Docker Hub
set /p "PLATFORM_CHOICE=Choose (1 or 2): "

if "!PLATFORM_CHOICE!"=="1" (
  set /p "ACR_NAME=Enter the Azure Container Registry name: "
  set "REGISTRY_HOST=!ACR_NAME!.azurecr.io"
  echo Logging in to the Azure Container Registry
  az acr login --name !ACR_NAME!
  if !ERRORLEVEL! neq 0 (
    echo ACR login failed
    exit /b 1
  )
) else if "!PLATFORM_CHOICE!"=="2" (
  set /p "DOCKER_USERNAME=Enter your Docker Hub username: "
  set /p "DOCKER_PASSWORD=Enter your Docker Hub password or access token: "
  set "REGISTRY_HOST=docker.io/!DOCKER_USERNAME!"
  echo Logging in to Docker Hub
  echo !DOCKER_PASSWORD! | docker login --username !DOCKER_USERNAME! --password-stdin
  if !ERRORLEVEL! neq 0 (
    echo Docker Hub login failed
    exit /b 1
  )
) else (
  echo Invalid choice - !PLATFORM_CHOICE!
  exit /b 1
)

set /p "RAW_TAG=Enter the image tag (or press Enter for latest): "

powershell -NoProfile -Command "$n = '%PROJECT_NAME%'.ToLower() -replace '[^a-z0-9]+','-' -replace '^-+','' -replace '-+$',''; $t = ('!RAW_TAG!').ToLower() -replace '[^a-z0-9._-]+','-' -replace '^-+','' -replace '-+$',''; if (-not $t) { $t = 'latest' }; $full = '%REGISTRY_HOST%' + '/' + $n + ':' + $t; Write-Host ''; Write-Host ('Building ' + $full + ' ...'); docker build -f Dockerfile -t $full .; if ($LASTEXITCODE -ne 0) { Write-Host 'Docker build failed'; exit 1 }; Write-Host ''; Write-Host ('Pushing ' + $full + ' ...'); docker push $full; if ($LASTEXITCODE -ne 0) { Write-Host 'Docker push failed'; exit 1 }"
if !ERRORLEVEL! neq 0 (
  echo Docker build and push failed
  exit /b 1
)
