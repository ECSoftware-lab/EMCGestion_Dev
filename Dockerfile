# ===================== build =====================
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
 
COPY EMCGestion.sln ./
COPY EMC.BuildingBlocks/*.csproj EMC.BuildingBlocks/
COPY EMC.Domain/*.csproj EMC.Domain/
COPY EMC.Application/*.csproj EMC.Application/
COPY EMC.Infrastructure/*.csproj EMC.Infrastructure/
COPY EMC.Presentation/*.csproj EMC.Presentation/ 
 
RUN --mount=type=secret,id=GITHUB_USERNAME     --mount=type=secret,id=GITHUB_TOKEN     bash -lc 'u=$(cat /run/secrets/GITHUB_USERNAME); t=$(cat /run/secrets/GITHUB_TOKEN);     dotnet nuget add source "https://nuget.pkg.github.com/ECSoftware-lab/index.json" -n github -u "$u" -p "$t" --store-password-in-clear-text &&     dotnet restore EMC.Presentation/EMC.Presentation.csproj &&     dotnet nuget remove source github'
 
COPY . .
 
RUN dotnet publish EMC.Presentation/EMC.Presentation.csproj -c Release -o /app/publish /p:UseAppHost=false
 
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

COPY --from=build /app/publish ./
COPY certs/ ./certs/

ENV ASPNETCORE_URLS=http://+:80
ENV ASPNETCORE_ENVIRONMENT=Production

EXPOSE 80
ENTRYPOINT ["dotnet", "EMC.Presentation.dll"]