# syntax=docker/dockerfile:1

# 1. React bouwen
FROM node:24-slim AS frontend
WORKDIR /src
ADD https://github.com/kennethhaspeel/11klassiekers_2026_front.git#main /src
RUN npm ci --no-audit --no-fund
# Vite bakt VITE_-variabelen tijdens de build in de JavaScript
ARG VITE_TURNSTILE_SITE_KEY
ENV VITE_TURNSTILE_SITE_KEY=$VITE_TURNSTILE_SITE_KEY
RUN npm run build -- --outDir /dist

# 2. .NET publiceren
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS backend
WORKDIR /src
COPY 11klassiekers_2027_back.csproj .
RUN dotnet restore 11klassiekers_2027_back.csproj
COPY . .
RUN dotnet publish 11klassiekers_2027_back.csproj -c Release -o /app --no-restore

# 3. Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=backend /app .
COPY --from=frontend /dist ./wwwroot
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "11klassiekers_2027_back.dll"]
