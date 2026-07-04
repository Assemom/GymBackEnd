FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["GymBackEnd.csproj", "."]
RUN dotnet restore "GymBackEnd.csproj"
COPY . .
RUN dotnet build "GymBackEnd.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "GymBackEnd.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://+:80
ENTRYPOINT ["dotnet", "GymBackEnd.dll"]
