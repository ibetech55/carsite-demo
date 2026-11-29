FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY . .

RUN dotnet publish "CarSiteDemo.csproj" -o /build /p:UseAppHost=false 

FROM mcr.microsoft.com/dotnet/aspnet:10.0

WORKDIR /app

COPY --from=build /build .

ENTRYPOINT ["dotnet", "CarSiteDemo.dll", "--urls", "http://0.0.0.0:5034"]




 