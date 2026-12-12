FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Directory.Build.props ./
COPY src/QuoteHub.Domain/QuoteHub.Domain.csproj src/QuoteHub.Domain/
COPY src/QuoteHub.Application/QuoteHub.Application.csproj src/QuoteHub.Application/
COPY src/QuoteHub.Infrastructure/QuoteHub.Infrastructure.csproj src/QuoteHub.Infrastructure/
COPY src/QuoteHub.Api/QuoteHub.Api.csproj src/QuoteHub.Api/
RUN dotnet restore src/QuoteHub.Api/QuoteHub.Api.csproj

COPY src/ src/
RUN dotnet publish src/QuoteHub.Api/QuoteHub.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
RUN apt-get update \
    && apt-get install -y --no-install-recommends tini \
    && rm -rf /var/lib/apt/lists/*
WORKDIR /app
COPY --from=build /app .

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
USER $APP_UID

ENTRYPOINT ["tini", "--", "dotnet", "QuoteHub.Api.dll"]
