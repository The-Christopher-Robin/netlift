FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["src/CatalogApi/CatalogApi.csproj", "CatalogApi/"]
RUN dotnet restore "CatalogApi/CatalogApi.csproj"

COPY src/CatalogApi/ CatalogApi/
WORKDIR /src/CatalogApi
RUN dotnet publish -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0-jammy-chiseled AS runtime
WORKDIR /app

RUN addgroup --gid 1001 appgroup && adduser --uid 1001 --ingroup appgroup --disabled-password appuser || true

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
ENV DOTNET_RUNNING_IN_CONTAINER=true
ENV COMPlus_EnableDiagnostics=0
EXPOSE 8080

USER 1001
ENTRYPOINT ["dotnet", "CatalogApi.dll"]
