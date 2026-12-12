# Imagem única para os hosts .NET. Uso:
#   docker build -f api/Dockerfile --build-arg PROJETO=Qfc.Admin.Api api/
ARG DOTNET_VERSION=10.0

FROM mcr.microsoft.com/dotnet/sdk:${DOTNET_VERSION} AS build
ARG PROJETO
WORKDIR /src
COPY . .
RUN test -n "$PROJETO" \
 && dotnet restore "src/${PROJETO}/${PROJETO}.csproj" -p:TreatWarningsAsErrors=false \
 && dotnet publish "src/${PROJETO}/${PROJETO}.csproj" -c Release -o /app --no-restore /p:UseAppHost=false /p:TreatWarningsAsErrors=false

FROM mcr.microsoft.com/dotnet/aspnet:${DOTNET_VERSION} AS final
RUN apt-get update \
 && apt-get install -y --no-install-recommends libgssapi-krb5-2 \
 && rm -rf /var/lib/apt/lists/*
ARG PROJETO
ENV ASPNETCORE_HTTP_PORTS=8080 \
    DOTNET_RUNNING_IN_CONTAINER=true \
    QFC_ENTRADA=${PROJETO}.dll
WORKDIR /app
COPY --from=build /app .
RUN mkdir -p /keys && chown -R $APP_UID /keys
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["sh", "-c", "exec dotnet \"$QFC_ENTRADA\""]
