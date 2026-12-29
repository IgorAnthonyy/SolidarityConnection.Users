FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
ENV ASPNETCORE_ENVIRONMENT=Production
COPY SolidarityConnection.Users.slnx ./
COPY src/SolidarityConnection.Users.Domain/SolidarityConnection.Users.Domain.csproj src/SolidarityConnection.Users.Domain/
COPY src/SolidarityConnection.Users.Application/SolidarityConnection.Users.Application.csproj src/SolidarityConnection.Users.Application/
COPY src/SolidarityConnection.Users.Infrastructure/SolidarityConnection.Users.Infrastructure.csproj src/SolidarityConnection.Users.Infrastructure/
COPY src/SolidarityConnection.Users.Api/SolidarityConnection.Users.Api.csproj src/SolidarityConnection.Users.Api/

RUN dotnet restore src/SolidarityConnection.Users.Api/SolidarityConnection.Users.Api.csproj

COPY src/ src/
RUN dotnet publish src/SolidarityConnection.Users.Api/SolidarityConnection.Users.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "SolidarityConnection.Users.Api.dll"]
