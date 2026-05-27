FROM node:22-alpine AS frontend
WORKDIR /app

COPY package.json package-lock.json ./
COPY apps/admin/package.json apps/admin/package.json
COPY apps/mobile/package.json apps/mobile/package.json
RUN npm ci

COPY apps apps
RUN npm run build

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS backend
WORKDIR /src

COPY LibraryManagement.sln ./
COPY src/Library.Api/Library.Api.csproj src/Library.Api/
RUN dotnet restore src/Library.Api/Library.Api.csproj

COPY src/Library.Api src/Library.Api
COPY --from=frontend /app/apps/admin/dist src/Library.Api/wwwroot/admin
COPY --from=frontend /app/apps/mobile/dist src/Library.Api/wwwroot/m
RUN dotnet publish src/Library.Api/Library.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=backend /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "Library.Api.dll"]
