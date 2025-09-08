# Consultez https://aka.ms/customizecontainer pour savoir comment personnaliser votre conteneur de débogage et comment Visual Studio utilise ce Dockerfile pour générer vos images afin d’accélérer le débogage.

# Cet index est utilisé lors de l’exécution à partir de VS en mode rapide (par défaut pour la configuration de débogage)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
RUN apt-get update && apt-get install -y curl libcurl4-openssl-dev libssl-dev libxml2-dev
RUN apt-get install -y --no-install-recommends ca-certificates

COPY CertificateMJ_root.crt /usr/local/share/ca-certificates/mailjet-root.crt
COPY CertificateMJ_interm.crt /usr/local/share/ca-certificates/mailjet-intermediate.crt

RUN update-ca-certificates \
    && rm -rf /var/lib/apt/lists/*
RUN mkdir keys && chmod 777 keys
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081


# Cette phase est utilisée pour générer le projet de service
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Camagru42.csproj", "."]
RUN dotnet restore "./Camagru42.csproj"
COPY . .
WORKDIR "/src/."
RUN dotnet build "./Camagru42.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Cette étape permet de publier le projet de service à copier dans la phase finale
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Camagru42.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Cette phase est utilisée en production ou lors de l’exécution à partir de VS en mode normal (par défaut quand la configuration de débogage n’est pas utilisée)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

USER root
RUN mkdir -p wwwroot/uploads && chown -R $APP_UID:$APP_UID wwwroot/uploads
USER $APP_UID

ENTRYPOINT ["dotnet", "Camagru42.dll"]