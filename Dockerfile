FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY QuickBuy.Api/QuickBuy.Api.csproj QuickBuy.Api/
COPY QuickBuy.Dominio/QuickBuy.Dominio.csproj QuickBuy.Dominio/
COPY QuickBuy.Repositorio/QuickBuy.Repositorio.csproj QuickBuy.Repositorio/
RUN dotnet restore QuickBuy.Api/QuickBuy.Api.csproj

COPY QuickBuy.Api/ QuickBuy.Api/
COPY QuickBuy.Dominio/ QuickBuy.Dominio/
COPY QuickBuy.Repositorio/ QuickBuy.Repositorio/
RUN dotnet publish QuickBuy.Api/QuickBuy.Api.csproj -c Release -f net10.0 --no-restore -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
CMD ["sh", "-c", "exec dotnet QuickBuy.Api.dll --urls http://0.0.0.0:${PORT:-8080}"]
