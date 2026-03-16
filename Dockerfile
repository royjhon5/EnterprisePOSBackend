FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["EnterprisePOS.API/EnterprisePOS.API.csproj", "EnterprisePOS.API/"]
RUN dotnet restore "EnterprisePOS.API/EnterprisePOS.API.csproj"

COPY . .
WORKDIR /src/EnterprisePOS.API
RUN dotnet publish "EnterprisePOS.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:10000
EXPOSE 10000

ENTRYPOINT ["dotnet", "EnterprisePOS.API.dll"]