# Use the official .NET 8 runtime image as the base image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

# Use the SDK image to build the application
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["MyMCP.csproj", "."]
RUN dotnet restore "./MyMCP.csproj"
COPY . .
WORKDIR "/src/."
RUN dotnet build "MyMCP.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "MyMCP.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "MyMCP.dll"]