#!/usr/bin/env bash
set -Eeuo pipefail
script_dir="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
cd "$script_dir/.."
"$script_dir/project-local.sh" start --compose 'api|http://localhost:5307|src/SecurityGateway.Api|http' 'ui|http://localhost:5407|src/SecurityGateway.LearningUi|http';
echo 'API: http://localhost:5307 | UI: http://localhost:5407'
