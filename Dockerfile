# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:9.0-alpine AS build
WORKDIR /src

COPY MiniSAP_ERP_UMG.csproj ./
RUN dotnet restore MiniSAP_ERP_UMG.csproj

COPY . ./
RUN dotnet publish MiniSAP_ERP_UMG.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:9.0-alpine AS runtime
WORKDIR /app

ENV ASPNETCORE_URLS=http://0.0.0.0:7860
ENV ASPNETCORE_ENVIRONMENT=Production

COPY --from=build /app/publish ./

EXPOSE 7860
ENTRYPOINT ["dotnet", "MiniSAP_ERP_UMG.dll"]
