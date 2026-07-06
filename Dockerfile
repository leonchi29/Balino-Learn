FROM mcr.microsoft.com/dotnet/aspnet:10.0-preview AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0-preview AS build
WORKDIR /src
COPY ["src/BalinoLearn.Web/BalinoLearn.Web.csproj", "src/BalinoLearn.Web/"]
RUN dotnet restore "src/BalinoLearn.Web/BalinoLearn.Web.csproj"
COPY . .
WORKDIR "/src/src/BalinoLearn.Web"
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production
ENTRYPOINT ["dotnet", "BalinoLearn.Web.dll"]
