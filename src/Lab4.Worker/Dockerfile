FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["Lab4.sln", "./"]
COPY ["src/Lab4.Worker/Lab4.Worker.csproj", "src/Lab4.Worker/"]
COPY ["src/Lab4.Shared/Lab4.Shared.csproj", "src/Lab4.Shared/"]

RUN dotnet restore "src/Lab4.Worker/Lab4.Worker.csproj"

COPY . .
RUN dotnet publish "src/Lab4.Worker/Lab4.Worker.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/runtime:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "Lab4.Worker.dll"]

