#!/bin/sh

set -e

echo "Applying database migrations..."

chmod +x ./efbundle
./efbundle

echo "Database migrations completed successfully."

echo "Starting Neo Coffee API..."

exec dotnet dotnet-ecommerce-api.dll