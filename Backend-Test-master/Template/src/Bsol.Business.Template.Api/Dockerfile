# Consulte https://aka.ms/customizecontainer para aprender a personalizar su contenedor de depuración y cómo Visual Studio usa este Dockerfile para compilar sus imágenes para una depuración más rápida.

# Esta fase se usa cuando se ejecuta desde VS en modo rápido (valor predeterminado para la configuración de depuración)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081


# Esta fase se usa para compilar el proyecto de servicio
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Template/nuget.config", "Template/"]
COPY ["Template/src/Bsol.Business.Template.Api/Bsol.Business.Template.Api.csproj", "Template/src/Bsol.Business.Template.Api/"]
COPY ["Template/src/Bsol.Business.Template.Core/Bsol.Business.Template.Core.csproj", "Template/src/Bsol.Business.Template.Core/"]
COPY ["Template/src/Bsol.Business.Template.SharedKernel/Bsol.Business.Template.SharedKernel.csproj", "Template/src/Bsol.Business.Template.SharedKernel/"]
COPY ["Template/src/Bsol.Business.Template.Infrastructure/Bsol.Business.Template.Infrastructure.csproj", "Template/src/Bsol.Business.Template.Infrastructure/"]
RUN dotnet restore "./Template/src/Bsol.Business.Template.Api/Bsol.Business.Template.Api.csproj"
COPY . .
WORKDIR "/src/Template/src/Bsol.Business.Template.Api"
RUN dotnet build "./Bsol.Business.Template.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Esta fase se usa para publicar el proyecto de servicio que se copiará en la fase final.
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Bsol.Business.Template.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Esta fase se usa en producción o cuando se ejecuta desde VS en modo normal (valor predeterminado cuando no se usa la configuración de depuración)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Bsol.Business.Template.Api.dll"]