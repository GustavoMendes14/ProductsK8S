# Etapa 1: compilar e preparar a aplicação
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /ProductsApi

# Copiar o projeto e restaurar suas dependências
COPY ["ProductsApi.csproj", "./"]
RUN dotnet restore "ProductsApi.csproj"

# Copiar o restante do código e publicar
COPY . .
RUN dotnet publish "ProductsApi.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

# Etapa 2: executar a aplicação
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# Configurar a porta HTTP da aplicação
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

# Trazer apenas os arquivos publicados
COPY --from=build /app/publish .

# Executar com o usuário sem privilégios da imagem oficial
USER app

# Iniciar a aplicação
ENTRYPOINT ["dotnet", "ProductsApi.dll"]