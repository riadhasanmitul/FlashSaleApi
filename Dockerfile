# ==============================================================================
# STAGE 1: Build & Publish (SDK Image)
# ==============================================================================
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy Solution file and Project files to cache package restores
COPY ["FlashSale.slnx", "./"]
COPY ["src/FlashSale.Domain/FlashSale.Domain.csproj", "src/FlashSale.Domain/"]
COPY ["src/FlashSale.Application/FlashSale.Application.csproj", "src/FlashSale.Application/"]
COPY ["src/FlashSale.Infrastructure/FlashSale.Infrastructure.csproj", "src/FlashSale.Infrastructure/"]
COPY ["src/FlashSale.Api/FlashSale.Api.csproj", "src/FlashSale.Api/"]
COPY ["tests/FlashSale.Tests/FlashSale.Tests.csproj", "tests/FlashSale.Tests/"]

# Restore NuGet packages
RUN dotnet restore "FlashSale.slnx"

# Copy entire source code tree
COPY . .

# Build solution in Release configuration
WORKDIR "/src/src/FlashSale.Api"
RUN dotnet build "FlashSale.Api.csproj" -c Release -o /app/build

# Publish output binaries
FROM build AS publish
RUN dotnet publish "FlashSale.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# ==============================================================================
# STAGE 2: Runtime Execution (Lightweight ASP.NET Runtime Image)
# ==============================================================================
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# Expose HTTP port 8080
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

# Copy published binaries from Stage 1
COPY --from=publish /app/publish .

# Set container entrypoint
ENTRYPOINT ["dotnet", "FlashSale.Api.dll"]
