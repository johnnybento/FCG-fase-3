FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/FGC.PaymentsAPI.Domain/FGC.PaymentsAPI.Domain.csproj", "src/FGC.PaymentsAPI.Domain/"]
COPY ["src/FGC.PaymentsAPI.Application/FGC.PaymentsAPI.Application.csproj", "src/FGC.PaymentsAPI.Application/"]
COPY ["src/FGC.PaymentsAPI.Infrastructure/FGC.PaymentsAPI.Infrastructure.csproj", "src/FGC.PaymentsAPI.Infrastructure/"]
COPY ["src/FGC.PaymentsAPI.API/FGC.PaymentsAPI.API.csproj", "src/FGC.PaymentsAPI.API/"]
RUN dotnet restore "src/FGC.PaymentsAPI.API/FGC.PaymentsAPI.API.csproj"
COPY src/ ./src/
RUN dotnet publish "src/FGC.PaymentsAPI.API/FGC.PaymentsAPI.API.csproj" -c Release -o /app/publish --no-restore /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/runtime:8.0
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "FGC.PaymentsAPI.API.dll"]
