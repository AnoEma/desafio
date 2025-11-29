FROM mcr.microsoft.com/dotnet/runtime:9.0-noble AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:9.0-noble AS build
WORKDIR /src

COPY ["Worker.csproj", "."]
RUN dotnet restore "Worker.csproj"

COPY . .

RUN dotnet publish "Worker.csproj" -c Release -o /app/publish --no-restore

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Worker.dll"]
