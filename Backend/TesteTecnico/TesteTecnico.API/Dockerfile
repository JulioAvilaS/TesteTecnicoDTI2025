# Estágio de construção (SDK para compilar o código)
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copia os arquivos de projetos (csproj) e restaura as dependências primeiro
COPY TesteTecnico.sln .
COPY TesteTecnico.API/*.csproj TesteTecnico.API/
COPY TesteTecnico.Application/*.csproj TesteTecnico.Application/
COPY TesteTecnico.Domain/*.csproj TesteTecnico.Domain/
COPY TesteTecnico.Infrastructure/*.csproj TesteTecnico.Infrastructure/
COPY TesteTecnico.Tests/*.csproj TesteTecnico.Tests/
RUN dotnet restore

# Copia todo o código-fonte
COPY . .

# Publica a API
WORKDIR /src/TesteTecnico.API
RUN dotnet publish -c Release -o /app/publish

# Estágio de runtime (ASP.NET Runtime para rodar o aplicativo)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# Define a porta 8080 (padrão no .NET 8)
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "TesteTecnico.API.dll"]