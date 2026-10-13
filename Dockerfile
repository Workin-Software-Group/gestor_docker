# ---------- build ----------
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Restaura primeiro só com os .csproj (cache de layer)
COPY WorkinGestor.sln .
COPY src/WorkinGestor.Application/WorkinGestor.Application.csproj src/WorkinGestor.Application/
COPY src/WorkinGestor.Infrastructure/WorkinGestor.Infrastructure.csproj src/WorkinGestor.Infrastructure/
COPY src/WorkinGestor.Web/WorkinGestor.Web.csproj src/WorkinGestor.Web/
RUN dotnet restore src/WorkinGestor.Web/WorkinGestor.Web.csproj

COPY src/ src/
RUN dotnet publish src/WorkinGestor.Web/WorkinGestor.Web.csproj -c Release -o /app/publish --no-restore

# ---------- runtime ----------
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production

COPY --from=build /app/publish .

# Chaves do Data Protection (usadas pelo ProtectedSessionStorage) — montar volume aqui
RUN mkdir -p /home/app/.aspnet/DataProtection-Keys && chown -R app:app /home/app/.aspnet

# Usuário não-root que já vem na imagem oficial
USER app

EXPOSE 8080

ENTRYPOINT ["dotnet", "WorkinGestor.Web.dll"]
