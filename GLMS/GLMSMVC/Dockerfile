# Base runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy csproj files (IMPORTANT for caching + shared project)
COPY ["GLMSMVC/GLMS.MVC.csproj", "GLMSMVC/"]
COPY ["GLMS.Shared/GLMS.Shared.csproj", "GLMS.Shared/"]

# Restore (SOLUTION ROOT CONTEXT)
RUN dotnet restore "GLMSMVC/GLMS.MVC.csproj"

# Copy everything
COPY . .

# Build
WORKDIR /src/GLMSMVC
RUN dotnet build "GLMS.MVC.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Publish
FROM build AS publish
RUN dotnet publish "GLMS.MVC.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Final runtime
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "GLMS.MVC.dll"]