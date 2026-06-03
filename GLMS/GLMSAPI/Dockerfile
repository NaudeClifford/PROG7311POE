# Base runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy csproj files FIRST (for restore caching)
COPY ["GLMSAPI/GLMS.API.csproj", "GLMSAPI/"]
COPY ["GLMS.Shared/GLMS.Shared.csproj", "GLMS.Shared/"]

# Restore (IMPORTANT)
RUN dotnet restore "GLMSAPI/GLMS.API.csproj"

# Copy everything
COPY . .

# Move into project folder
WORKDIR /src/GLMSAPI

# Build
RUN dotnet build "GLMS.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Publish
FROM build AS publish
RUN dotnet publish "GLMS.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Runtime
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "GLMS.API.dll"]