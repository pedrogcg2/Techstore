FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY TechStore.sln ./
COPY TechStoreModel/TechStoreModel.csproj TechStoreModel/
COPY TechStoreInfrastructure/TechStoreInfrastructure.csproj TechStoreInfrastructure/
COPY TechStoreView/TechStoreView.csproj TechStoreView/

RUN dotnet restore TechStore.sln

COPY . .

WORKDIR /src/TechStoreView
RUN dotnet build -c Release -o /app/build

FROM build AS publish
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

COPY --from=publish /app/publish .
COPY --from=build /src /src
COPY --from=build /app/build /src/TechStoreView/bin/Release/net9.0

# Install PostgreSQL client and .NET SDK
RUN apt-get update && apt-get install -y wget postgresql-client && rm -rf /var/lib/apt/lists/*
RUN wget https://dot.net/v1/dotnet-install.sh -O dotnet-install.sh \
    && chmod +x dotnet-install.sh \
    && ./dotnet-install.sh --channel 9.0 --install-dir /usr/share/dotnet \
    && rm dotnet-install.sh
RUN dotnet tool install --global dotnet-ef --version 9.*
ENV PATH="${PATH}:/root/.dotnet/tools"

COPY docker-entrypoint.sh /docker-entrypoint.sh
RUN chmod +x /docker-entrypoint.sh

ENTRYPOINT ["/docker-entrypoint.sh"]
