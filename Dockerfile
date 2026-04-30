FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Restore only project dependencies first for better Docker caching
COPY ["MyMCP.csproj", "./"]
RUN dotnet restore "MyMCP.csproj"

COPY . .
RUN dotnet publish "MyMCP.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:80
EXPOSE 80

ENTRYPOINT ["dotnet", "MyMCP.dll"]