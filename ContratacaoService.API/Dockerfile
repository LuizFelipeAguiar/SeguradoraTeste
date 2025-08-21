FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build

WORKDIR /src

# Copiar todos os .csproj necessários
COPY ContratacaoService.API/ContratacaoService.API.csproj ContratacaoService.API/
COPY ContratacaoService.Application/ContratacaoService.Application.csproj ContratacaoService.Application/
COPY ContratacaoService.Domain/ContratacaoService.Domain.csproj ContratacaoService.Domain/
COPY ContratacaoService.Infrastructure/ContratacaoService.Infrastructure.csproj ContratacaoService.Infrastructure/

# Restaurar dependências do projeto principal
RUN dotnet restore ContratacaoService.API/ContratacaoService.API.csproj

# Copiar todo o código fonte
COPY . .

# Build e publish
RUN dotnet build ContratacaoService.API/ContratacaoService.API.csproj -c Release -o /app/build
RUN dotnet publish ContratacaoService.API/ContratacaoService.API.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ContratacaoService.API.dll"]