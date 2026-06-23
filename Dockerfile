# ---------- build ----------
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# copia só os .csproj primeiro pra aproveitar o cache de restore
COPY ServiceOrderManager.sln ./
COPY src/ServiceOrderManager.Api/ServiceOrderManager.Api.csproj src/ServiceOrderManager.Api/
COPY src/ServiceOrderManager.Application/ServiceOrderManager.Application.csproj src/ServiceOrderManager.Application/
COPY src/ServiceOrderManager.Domain/ServiceOrderManager.Domain.csproj src/ServiceOrderManager.Domain/
COPY src/ServiceOrderManager.Infrastructure/ServiceOrderManager.Infrastructure.csproj src/ServiceOrderManager.Infrastructure/
COPY tests/ServiceOrderManager.Tests/ServiceOrderManager.Tests.csproj tests/ServiceOrderManager.Tests/
RUN dotnet restore src/ServiceOrderManager.Api/ServiceOrderManager.Api.csproj

# agora o resto do código e a publicação
COPY . .
RUN dotnet publish src/ServiceOrderManager.Api/ServiceOrderManager.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

# ---------- runtime ----------
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# a API escuta na 8080 dentro do container
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "ServiceOrderManager.Api.dll"]
