FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/TFC/TFC.Domain/TFC.Domain.csproj", "src/TFC/TFC.Domain/"]
COPY ["src/TFC/TFC.Application/TFC.Application.csproj", "src/TFC/TFC.Application/"]
COPY ["src/TFC/TFC.Infrastructure/TFC.Infrastructure.csproj", "src/TFC/TFC.Infrastructure/"]
COPY ["src/TFC/TFC.Api/TFC.Api.csproj", "src/TFC/TFC.Api/"]
RUN dotnet restore "src/TFC/TFC.Api/TFC.Api.csproj"
COPY . .
WORKDIR "/src/src/TFC/TFC.Api"
RUN dotnet build "TFC.Api.csproj" -c Debug -o /app/build

FROM build AS publish
ARG configuration=Release
RUN dotnet publish "TFC.Api.csproj" -c Debug -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TFC.Api.dll"]
