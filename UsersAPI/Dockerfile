FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/FGC.UsersAPI.Domain/FGC.UsersAPI.Domain.csproj", "src/FGC.UsersAPI.Domain/"]
COPY ["src/FGC.UsersAPI.Application/FGC.UsersAPI.Application.csproj", "src/FGC.UsersAPI.Application/"]
COPY ["src/FGC.UsersAPI.Infrastructure/FGC.UsersAPI.Infrastructure.csproj", "src/FGC.UsersAPI.Infrastructure/"]
COPY ["src/FGC.UsersAPI.API/FGC.UsersAPI.API.csproj", "src/FGC.UsersAPI.API/"]
RUN dotnet restore "src/FGC.UsersAPI.API/FGC.UsersAPI.API.csproj"
COPY src/ ./src/
RUN dotnet publish "src/FGC.UsersAPI.API/FGC.UsersAPI.API.csproj" -c Release -o /app/publish --no-restore /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "FGC.UsersAPI.API.dll"]
