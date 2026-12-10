
# Build the .NET 8 application
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY BankingDashboard.API.csproj ./
RUN dotnet restore BankingDashboard.API.csproj

COPY . ./
RUN dotnet publish BankingDashboard.API.csproj -c Release -o /app/publish --no-restore

# Run the application
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

COPY --from=build /app/publish ./

ENV ASPNETCORE_URLS=http://0.0.0.0:10000
ENV ASPNETCORE_ENVIRONMENT=Production

EXPOSE 10000

ENTRYPOINT ["dotnet", "BankingDashboard.API.dll"]
