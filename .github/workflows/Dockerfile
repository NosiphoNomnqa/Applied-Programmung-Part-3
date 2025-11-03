FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project files
COPY *.sln .
COPY AAPRPOEPART2/*.csproj ./AAPRPOEPART2/
RUN dotnet restore

# Copy everything else and build
COPY . .
WORKDIR /src/AAPRPOEPART2
RUN dotnet publish -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

# Install necessary tools
RUN apt-get update && apt-get install -y curl

ENTRYPOINT ["dotnet", "AAPRPOEPART2.dll"]
