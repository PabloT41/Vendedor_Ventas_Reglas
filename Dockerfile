FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["ComisionesVentas_MVC.csproj", "."]
RUN dotnet restore "ComisionesVentas_MVC.csproj" --ignore-failed-sources
COPY . .
RUN dotnet publish "ComisionesVentas_MVC.csproj" -c Release -o /app/publish /p:UseAppHost=false --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ComisionesVentas_MVC.dll"]
