# Build stage
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

ARG VERSION=0.0.0-local

COPY . .
RUN dotnet restore "src/Atlas.Mcp/Atlas.Mcp.csproj"
RUN dotnet publish "src/Atlas.Mcp/Atlas.Mcp.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:Version=${VERSION:-0.0.0-local}

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

# MCP HTTP endpoint listens on 8080 inside container
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "Atlas.Mcp.dll"]