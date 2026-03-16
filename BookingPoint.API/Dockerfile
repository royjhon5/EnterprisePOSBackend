# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy csproj first
COPY BookingPoint.API/*.csproj BookingPoint.API/
RUN dotnet restore BookingPoint.API/BookingPoint.API.csproj

# Copy everything else
COPY . .

# Publish
WORKDIR /src/BookingPoint.API
RUN dotnet publish BookingPoint.API.csproj -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:10000
EXPOSE 10000

ENTRYPOINT ["dotnet", "BookingPoint.API.dll"]