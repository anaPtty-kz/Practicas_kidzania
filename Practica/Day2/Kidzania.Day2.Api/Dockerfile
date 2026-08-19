FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project files first to leverage Docker layer cache for restore
COPY Practica/Day2/Kidzania.Day2.Api/Kidzania.Day2.Api.csproj Practica/Day2/Kidzania.Day2.Api/
COPY Practica/Day2/Kidzania.Day2.Application/Kidzania.Day2.Application.csproj Practica/Day2/Kidzania.Day2.Application/
COPY Practica/Day2/Kidzania.Day2.Domain/Kidzania.Day2.Domain.csproj Practica/Day2/Kidzania.Day2.Domain/
COPY Practica/Day2/Kidzania.Day2.Infrastructure/Kidzania.Day2.Infrastructure.csproj Practica/Day2/Kidzania.Day2.Infrastructure/
RUN dotnet restore Practica/Day2/Kidzania.Day2.Api/Kidzania.Day2.Api.csproj

# Copy full source and publish
COPY . .
RUN dotnet publish Practica/Day2/Kidzania.Day2.Api/Kidzania.Day2.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "Kidzania.Day2.Api.dll"]
