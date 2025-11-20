FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /App

COPY ./src/eShopOnWeb.Api.Gateway ./eShopOnWeb.Api.Gateway
RUN dotnet restore ./eShopOnWeb.Api.Gateway
RUN dotnet publish ./eShopOnWeb.Api.Gateway -o out

FROM mcr.microsoft.com/dotnet/aspnet:9.0
EXPOSE 8080
WORKDIR /App
COPY --from=build /App/out .
ENTRYPOINT ["dotnet", "eShopOnWeb.Api.Gateway.dll"]

