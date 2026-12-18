FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY Directory.Build.props DotnetVX.slnx ./
COPY src/DotnetVX.Api/DotnetVX.Api.csproj src/DotnetVX.Api/
RUN dotnet restore src/DotnetVX.Api/DotnetVX.Api.csproj

COPY src/DotnetVX.Api/ src/DotnetVX.Api/
RUN dotnet publish src/DotnetVX.Api/DotnetVX.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app

USER $APP_UID
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "DotnetVX.Api.dll"]
