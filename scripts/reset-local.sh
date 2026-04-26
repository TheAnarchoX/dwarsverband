#!/usr/bin/env bash
set -euo pipefail

read -r -p "Stop containers and remove local Docker volumes for Dwarsverband? [y/N] " answer

case "$answer" in
  y|Y|yes|YES)
    docker compose down -v
    ;;
  *)
    echo "Cancelled."
    ;;
esac
