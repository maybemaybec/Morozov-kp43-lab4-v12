FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["Lab4.sln", "./"]
COPY ["src/Lab4.Api/Lab4.Api.csproj", "src/Lab4.Api/"]
COPY ["src/Lab4.Shared/Lab4.Shared.csproj", "src/Lab4.Shared/"]

RUN dotnet restore "src/Lab4.Api/Lab4.Api.csproj"

COPY . .
RUN dotnet publish "src/Lab4.Api/Lab4.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "Lab4.Api.dll"]

