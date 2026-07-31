# デバッグ コンテナーをカスタマイズする方法と、Visual Studio がこの Dockerfile を使用してより高速なデバッグのためにイメージをビルドする方法については、https://aka.ms/customizecontainer をご覧ください。

# このステージは、VS から高速モードで実行するときに使用されます (デバッグ構成の既定値)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:6101
EXPOSE 6101


# このステージは、サービス プロジェクトのビルドに使用されます
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["MesWEB/CompareWorksheets.csproj", "MesWEB/"]
COPY ["MesWEB.ExcelCompare/CompareWorksheets.ExcelCompare.csproj", "MesWEB.ExcelCompare/"]
COPY ["MesWEB.Shared/CompareWorksheets.Shared.csproj", "MesWEB.Shared/"]
RUN dotnet restore "./MesWEB/CompareWorksheets.csproj"
COPY . .
WORKDIR "/src/MesWEB"
RUN dotnet build "./CompareWorksheets.csproj" -c $BUILD_CONFIGURATION -o /app/build

# このステージは、最終ステージにコピーするサービス プロジェクトを公開するために使用されます
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./CompareWorksheets.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# このステージは、運用環境または VS から通常モードで実行している場合に使用されます (デバッグ構成を使用しない場合の既定)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "CompareWorksheets.dll"]