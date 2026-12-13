# 1) Compilar con el SDK
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS compilar
WORKDIR /src
COPY . .
RUN dotnet publish AgroCaja.Api/AgroCaja.Api.csproj -c Release -o /app

# 2) Ejecutar solo con el runtime (imagen más liviana)
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=compilar /app .
EXPOSE 8080
ENTRYPOINT ["dotnet", "AgroCaja.Api.dll"]
