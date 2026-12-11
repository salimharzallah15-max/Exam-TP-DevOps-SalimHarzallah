
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# TODO 1 : Copier uniquement le fichier .csproj de l'API dans src/CompanyProjectsApi/
COPY src/CompanyProjectsApi/CompanyProjectsApi.csproj src/CompanyProjectsApi/

# TODO 2 : Installer/restaurer les dépendances
RUN dotnet restore src/CompanyProjectsApi/CompanyProjectsApi.csproj

COPY . .

RUN dotnet publish src/CompanyProjectsApi/CompanyProjectsApi.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# TODO 3 : Exposer le port d'écoute interne par défaut (8080)
EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "CompanyProjectsApi.dll"]
