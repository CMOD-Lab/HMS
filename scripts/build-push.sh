#!/bin/bash
set -e
set -o pipefail

PROJECT_NAME="HMS_Container"

echo "=== Build and push ${PROJECT_NAME} ==="
echo ""
echo "Select the target platform:"
echo "  1) Azure Container Registry (Azure_AKS)"
echo "  2) Docker Hub"
set -e
read -rp "Choose (1 or 2): " PLATFORM_CHOICE

if [ "$PLATFORM_CHOICE" = "1" ]; then
    read -rp "Enter the Azure Container Registry name: " ACR_NAME
    REGISTRY="${ACR_NAME}.azurecr.io"
    echo "Logging in to the Azure Container Registry..."
    az acr login --name "$ACR_NAME"
elif [ "$PLATFORM_CHOICE" = "2" ]; then
    read -rp "Enter your Docker Hub username: " DOCKER_USERNAME
    read -rsp "Enter your Docker Hub password or access token: " DOCKER_PASSWORD
    echo ""
    echo "Logging in to Docker Hub..."
    echo "$DOCKER_PASSWORD" | docker login --username "$DOCKER_USERNAME" --password-stdin
    REGISTRY="docker.io/${DOCKER_USERNAME}"
else
    echo "Invalid choice: ${PLATFORM_CHOICE}" >&2
    exit 1
fi

IMAGE_NAME=$(echo "$PROJECT_NAME" | tr '[:upper:]' '[:lower:]' | tr -cs 'a-z0-9' '-' | sed 's/^-*//;s/-*$//')

read -rp "Enter the image tag (or press Enter for latest): " RAW_TAG
IMAGE_TAG=$(echo "$RAW_TAG" | tr '[:upper:]' '[:lower:]' | tr -cs 'a-z0-9._-' '-' | sed 's/^-*//;s/-*$//')
IMAGE_TAG="${IMAGE_TAG:-latest}"
FULL_IMAGE_NAME="${REGISTRY}/${IMAGE_NAME}:${IMAGE_TAG}"

echo ""
echo "Building ${FULL_IMAGE_NAME} ..."
docker build -f Dockerfile -t "$FULL_IMAGE_NAME" .

echo ""
echo "Pushing ${FULL_IMAGE_NAME} ..."
docker push "$FULL_IMAGE_NAME"

echo ""
echo "Done. Image pushed: ${FULL_IMAGE_NAME}"
