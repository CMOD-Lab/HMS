@echo off
setlocal enabledelayedexpansion

set "PROJECT_NAME=HMS_Container"
set "IMAGE_NAME=hms-container"
set "NAMESPACE=hms-container"

echo === Deploy %IMAGE_NAME% to Azure AKS ===
echo.

set /p "RESOURCE_GROUP=Enter the Azure resource group name: "
set /p "CLUSTER_NAME=Enter the AKS cluster name: "
set /p "IMAGE_URI=Enter the image URI (full path with registry and tag): "

echo.
echo Enter the credentials for the application
set /p "DB_CONNECTION_STRING=Enter DB_CONNECTION_STRING: "
set /p "REDIS_CONNECTION_STRING=Enter REDIS_CONNECTION_STRING: "

if "%DB_CONNECTION_STRING%"=="" (
  echo Both credentials are required
  exit /b 1
)
if "%REDIS_CONNECTION_STRING%"=="" (
  echo Both credentials are required
  exit /b 1
)

echo.
echo Configuring kubectl for the AKS cluster ...
az aks get-credentials --resource-group %RESOURCE_GROUP% --name %CLUSTER_NAME%
if !ERRORLEVEL! neq 0 (
  echo Failed to configure kubectl for the AKS cluster
  echo   Check that the Azure CLI is installed and authenticated
  exit /b 1
)

echo Checking kubectl connection ...
kubectl cluster-info
if !ERRORLEVEL! neq 0 (
  echo kubectl cannot reach the cluster
  exit /b 1
)

echo Replacing the image placeholder in kubernetes/deployment.yaml ...
powershell -NoProfile -Command "$p = 'kubernetes/deployment.yaml'; $t = [System.IO.File]::ReadAllText($p); $t = $t.Replace('{{IMAGE_URI}}', '%IMAGE_URI%'); [System.IO.File]::WriteAllText($p, $t)"
if !ERRORLEVEL! neq 0 (
  echo Failed to replace the image placeholder
  exit /b 1
)

echo Applying the namespace ...
kubectl apply -f kubernetes/namespace.yaml
if !ERRORLEVEL! neq 0 (
  echo Failed to apply kubernetes/namespace.yaml
  exit /b 1
)

echo Creating the secrets ...
kubectl create secret generic hms-container-secrets -n %NAMESPACE% --from-literal=DB_CONNECTION_STRING="%DB_CONNECTION_STRING%" --from-literal=REDIS_CONNECTION_STRING="%REDIS_CONNECTION_STRING%" --dry-run=client -o yaml | kubectl apply -f -
if !ERRORLEVEL! neq 0 (
  echo Failed to create the secrets
  exit /b 1
)

echo Applying the deployment ...
kubectl apply -f kubernetes/deployment.yaml
if !ERRORLEVEL! neq 0 (
  echo Failed to apply kubernetes/deployment.yaml
  exit /b 1
)

echo Applying the service ...
kubectl apply -f kubernetes/service.yaml
if !ERRORLEVEL! neq 0 (
  echo Failed to apply kubernetes/service.yaml
  exit /b 1
)

echo Applying the ingress ...
kubectl apply -f kubernetes/ingress.yaml
if !ERRORLEVEL! neq 0 (
  echo Failed to apply kubernetes/ingress.yaml
  exit /b 1
)

echo.
echo Waiting for the rollout ...
kubectl rollout status deployment/hms-container -n %NAMESPACE%
if !ERRORLEVEL! neq 0 (
  echo Rollout failed. To roll back
  echo   kubectl rollout undo deployment/hms-container -n %NAMESPACE%
  exit /b 1
)

kubectl get pods,svc,ingress -n %NAMESPACE%
if !ERRORLEVEL! neq 0 (
  echo Failed to list resources
  exit /b 1
)

powershell -NoProfile -Command "$h = (kubectl get ingress hms-container-ingress -n %NAMESPACE% -o 'jsonpath={.spec.rules[0].host}'); Write-Host ''; Write-Host ('Application URL: https://' + $h)"

echo.
echo To roll back a failed deployment
echo   kubectl rollout undo deployment/hms-container -n %NAMESPACE%
