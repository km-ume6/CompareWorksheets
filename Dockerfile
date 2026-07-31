FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["CompareWorksheets.sln", "./"]
COPY ["docker-compose.dcproj", "./"]
COPY ["docker-compose.yml", "./"]
COPY ["docker-compose.override.yml", "./"]
COPY ["MesWEB/CompareWorksheets.csproj", "MesWEB/"]
COPY ["MesWEB.Shared/CompareWorksheets.Shared.csproj", "MesWEB.Shared/"]
COPY ["MesWEB.ExcelCompare/CompareWorksheets.ExcelCompare.csproj", "MesWEB.ExcelCompare/"]

RUN dotnet restore "CompareWorksheets.sln"

COPY ["MesWEB/appsettings.json", "MesWEB/"]
COPY . .

WORKDIR /src/MesWEB
RUN dotnet publish "CompareWorksheets.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:6101
ENV ASPNETCORE_ENVIRONMENT=Production

EXPOSE 6101

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "CompareWorksheets.dll"]

