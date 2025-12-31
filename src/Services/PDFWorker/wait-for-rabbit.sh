#!/bin/sh
set -e

host="$1"
port="$2"
shift 2
cmd="$@"

echo "Waiting for RabbitMQ at $host:$port..."

# Retry until RabbitMQ accepts TCP connections
while ! nc -z "$host" "$port"; do
  echo "$(date) - RabbitMQ not ready, retrying in 5s..."
  sleep 5
done

echo "RabbitMQ is ready, starting application..."
exec "$@"
