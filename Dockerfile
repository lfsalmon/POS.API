FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY POS.API/POS.API.csproj POS.API/
COPY POS.Data/POS.Data.csproj POS.Data/
COPY POS.Domain/POS.Domain.csproj POS.Domain/
COPY POS.Repositories/POS.Repositories.csproj POS.Repositories/
COPY POS.Services/POS.Services.csproj POS.Services/

RUN dotnet restore POS.API/POS.API.csproj

COPY POS.API/ POS.API/
COPY POS.Data/ POS.Data/
COPY POS.Domain/ POS.Domain/
COPY POS.Repositories/ POS.Repositories/
COPY POS.Services/ POS.Services/

RUN dotnet publish POS.API/POS.API.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

COPY --from=build /app/publish .
COPY POS.API/docker-entrypoint.sh /docker-entrypoint.sh
RUN sed -i 's/\r$//' /docker-entrypoint.sh
RUN chmod +x /docker-entrypoint.sh

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["/docker-entrypoint.sh"]
