FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/FGC.NotificationsAPI.Domain/FGC.NotificationsAPI.Domain.csproj", "src/FGC.NotificationsAPI.Domain/"]
COPY ["src/FGC.NotificationsAPI.Application/FGC.NotificationsAPI.Application.csproj", "src/FGC.NotificationsAPI.Application/"]
COPY ["src/FGC.NotificationsAPI.Infrastructure/FGC.NotificationsAPI.Infrastructure.csproj", "src/FGC.NotificationsAPI.Infrastructure/"]
COPY ["src/FGC.NotificationsAPI.API/FGC.NotificationsAPI.API.csproj", "src/FGC.NotificationsAPI.API/"]
RUN dotnet restore "src/FGC.NotificationsAPI.API/FGC.NotificationsAPI.API.csproj"
COPY src/ ./src/
RUN dotnet publish "src/FGC.NotificationsAPI.API/FGC.NotificationsAPI.API.csproj" -c Release -o /app/publish --no-restore /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/runtime:8.0
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "FGC.NotificationsAPI.API.dll"]
