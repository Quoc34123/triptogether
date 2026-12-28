FROM mcr.microsoft.com/dotnet/sdk:10.0.405 AS build
WORKDIR /src
COPY global.json ./
COPY backend/ ./backend/
RUN dotnet publish backend/src/TripTogether.Api/TripTogether.Api.csproj -c Release -o /out

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /out .
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "TripTogether.Api.dll"]
