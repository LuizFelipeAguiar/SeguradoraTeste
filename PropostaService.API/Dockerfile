FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build

WORKDIR /src

# Copiar todos os .csproj necessários
COPY PropostaService.API/PropostaService.API.csproj PropostaService.API/
COPY PropostaService.Application/PropostaService.Application.csproj PropostaService.Application/
COPY PropostaService.Domain/PropostaService.Domain.csproj PropostaService.Domain/
COPY PropostaService.Infrastructure/PropostaService.Infrastructure.csproj PropostaService.Infrastructure/

# Restaurar dependências do projeto principal
RUN dotnet restore PropostaService.API/PropostaService.API.csproj

# Copiar todo o código fonte
COPY . .

# Build e publish
RUN dotnet build PropostaService.API/PropostaService.API.csproj -c Release -o /app/build
RUN dotnet publish PropostaService.API/PropostaService.API.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "PropostaService.API.dll"]