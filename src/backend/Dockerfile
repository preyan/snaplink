FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["SnapLink.Api.csproj", "./"]
RUN dotnet restore "SnapLink.Api.csproj"

COPY . .
RUN dotnet publish "SnapLink.Api.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

USER app
EXPOSE 8080

ENV ASPNETCORE_URLS=http://+:8080

COPY --from=build --chown=app:app /app/publish .

HEALTHCHECK --interval=30s --timeout=3s --start-period=10s --retries=3 \
    CMD wget -q -O /dev/null http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "SnapLink.Api.dll"]
