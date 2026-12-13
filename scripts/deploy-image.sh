#!/bin/bash
set -e
set -o pipefail

PROJECT_NAME="HMS_Container"
IMAGE_NAME=$(echo "$PROJECT_NAME" | tr '[:upper:]' '[:lower:]' | tr -cs 'a-z0-9' '-' | sed 's/^-*//;s/-*$//')
NAMESPACE="$IMAGE_NAME"

echo "=== Deploy ${IMAGE_NAME} to Azure AKS ==="

read -rp "Enter the Azure resource group name: " RESOURCE_GROUP
read -rp "Enter the AKS cluster name: " CLUSTER_NAME
read -rp "Enter the image URI (full path with registry and tag): " IMAGE_URI

echo ""
echo "Enter the credentials for the application (values are not echoed):"
read -rsp "Enter DB_CONNECTION_STRING: " DB_CONNECTION_STRING
echo
read -rsp "Enter REDIS_CONNECTION_STRING: " REDIS_CONNECTION_STRING
echo

if [ -z "$DB_CONNECTION_STRING" ] || [ -z "$REDIS_CONNECTION_STRING" ]; then
  echo "Both credentials are required; aborting." >&2
  exit 1
fi

trap 'rc=$?; echo ""; echo "Deployment failed (exit $rc). To roll back:"; echo "  kubectl rollout undo deployment/'"$IMAGE_NAME"' -n '"$NAMESPACE"'"' ERR

echo ""
echo "Configuring kubectl for the AKS cluster..."
az aks get-credentials --resource-group "$RESOURCE_GROUP" --name "$CLUSTER_NAME"

echo "Checking kubectl connection..."
kubectl cluster-info

echo "Replacing the image placeholder in kubernetes/deployment.yaml..."
sed -i.bak 's|{{IMAGE_URI}}|'"$IMAGE_URI"'|g' kubernetes/deployment.yaml
rm -f kubernetes/deployment.yaml.bak

echo "Applying the namespace..."
kubectl apply -f kubernetes/namespace.yaml

echo "Creating the secrets..."
kubectl create secret generic "${IMAGE_NAME}-secrets" -n "$NAMESPACE" \
  --from-literal=DB_CONNECTION_STRING="$DB_CONNECTION_STRING" \
  --from-literal=REDIS_CONNECTION_STRING="$REDIS_CONNECTION_STRING" \
  --dry-run=client -o yaml | kubectl apply -f -

echo "Applying the deployment..."
kubectl apply -f kubernetes/deployment.yaml

echo "Applying the service..."
kubectl apply -f kubernetes/service.yaml

echo "Applying the ingress..."
kubectl apply -f kubernetes/ingress.yaml

echo ""
echo "Waiting for the rollout..."
kubectl rollout status deployment/"$IMAGE_NAME" -n "$NAMESPACE"

kubectl get pods,svc,ingress -n "$NAMESPACE"

INGRESS_HOST=$(kubectl get ingress "${IMAGE_NAME}-ingress" -n "$NAMESPACE" -o jsonpath='{.spec.rules[0].host}')

echo ""
echo "Application URL: https://${INGRESS_HOST}"
echo ""
echo "To roll back a failed deployment:"
echo "  kubectl rollout undo deployment/${IMAGE_NAME} -n ${NAMESPACE}"
