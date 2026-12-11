FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
ARG GIT_COMMIT
COPY ["app/Hutch.Relay/Hutch.Relay.csproj", "app/Hutch.Relay/"]
COPY ["lib/Hutch.Rackit/Hutch.Rackit.csproj", "lib/Hutch.Rackit/"]
RUN dotnet restore "app/Hutch.Relay/Hutch.Relay.csproj"
COPY . .
WORKDIR "/src/app/Hutch.Relay"

FROM build AS publish
RUN dotnet publish "Hutch.Relay.csproj" -c Release -o /app/publish /p:UseAppHost=false \
    -p:InformationalVersion="$GIT_COMMIT" \
    -p:SourceRevisionId="$GIT_COMMIT" \
    -p:IncludeSourceRevisionInInformationalVersion=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Hutch.Relay.dll"]
