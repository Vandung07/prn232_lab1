FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["global.json", "./"]
COPY ["PRN232.LAB1.sln", "./"]
COPY ["PRN232.LAB1.API/PRN232.LAB1.API.csproj", "PRN232.LAB1.API/"]
COPY ["PRN232.LAB1.Services/PRN232.LAB1.Services.csproj", "PRN232.LAB1.Services/"]
COPY ["PRN232.LAB1.Repositories/PRN232.LAB1.Repositories.csproj", "PRN232.LAB1.Repositories/"]

RUN dotnet restore "PRN232.LAB1.API/PRN232.LAB1.API.csproj"

COPY . .
RUN dotnet publish "PRN232.LAB1.API/PRN232.LAB1.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "PRN232.LAB1.API.dll"]
