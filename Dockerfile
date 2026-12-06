
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src


COPY UsersManagement.Web.csproj ./
COPY domain/UsersManagement.Domain.csproj ./domain/
COPY application/UsersManagement.Application.csproj ./application/
COPY infrastructure/UsersManagement.Infrastructure.csproj ./infrastructure/
RUN dotnet restore UsersManagement.Web.csproj

COPY . .
RUN dotnet publish UsersManagement.Web.csproj -c Release -o /app/publish /p:UseAppHost=false

# Etapa 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "UsersManagement.Web.dll"]