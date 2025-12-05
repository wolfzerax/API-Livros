FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 5154
ENV ASPNETCORE_URLS=http://+:5154

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copia os arquivos de projeto
COPY . .

# Restaura dependências
RUN dotnet restore WebAppLibrary/WebAppLibrary.csproj

# Copia o restante do código
WORKDIR /src/WebAppLibrary
RUN dotnet publish -c Release -o /app

FROM base AS final
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_ENVIRONMENT=Docker
ENTRYPOINT ["dotnet", "WebAppLibrary.dll"]
