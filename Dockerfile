# ── Stage 1: Build ────────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Restore dependencies first (layer-cache friendly)
COPY ["src/Jathagam.Api/Jathagam.Api.csproj",                       "src/Jathagam.Api/"]
COPY ["src/Jathagam.Application/Jathagam.Application.csproj",       "src/Jathagam.Application/"]
COPY ["src/Jathagam.Domain/Jathagam.Domain.csproj",                 "src/Jathagam.Domain/"]
COPY ["src/Jathagam.Infrastructure/Jathagam.Infrastructure.csproj", "src/Jathagam.Infrastructure/"]
COPY ["src/Jathagam.Persistence/Jathagam.Persistence.csproj",       "src/Jathagam.Persistence/"]
COPY ["src/Jathagam.Services.Astrology/Jathagam.Services.Astrology.csproj",     "src/Jathagam.Services.Astrology/"]
COPY ["src/Jathagam.Services.Predictions/Jathagam.Services.Predictions.csproj", "src/Jathagam.Services.Predictions/"]
RUN dotnet restore "src/Jathagam.Api/Jathagam.Api.csproj"

# Copy everything and publish
COPY . .
RUN dotnet publish "src/Jathagam.Api/Jathagam.Api.csproj" \
    -c Release -o /app/publish \
    --no-restore

# ── Stage 2: Runtime ──────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Swiss Ephemeris data files (mounted at runtime via volume)
ENV SWEPH_PATH=/app/sweph

EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "Jathagam.Api.dll"]
