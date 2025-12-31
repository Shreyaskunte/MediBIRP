# ---------- BUILD ----------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy all files and restore
COPY . .
RUN dotnet restore src/Services/PDFWorker/PDFWorker.csproj

# Publish the PDFWorker project
RUN dotnet publish src/Services/PDFWorker/PDFWorker.csproj -c Release -o /app/publish

# ---------- RUNTIME ----------
FROM mcr.microsoft.com/dotnet/runtime:8.0
WORKDIR /app

# Copy the published output
COPY --from=build /app/publish .

# Copy the wait-for-rabbit script
COPY wait-for-rabbit.sh /app/wait-for-rabbit.sh
RUN chmod +x /app/wait-for-rabbit.sh

# Start the container with the wait script
ENTRYPOINT ["/app/wait-for-rabbit.sh", "rabbitmq", "5672", "dotnet", "PDFWorker.dll"]
