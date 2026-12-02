FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY SocialScale.slnx ./
COPY SocialScale.Domain/SocialScale.Domain.csproj SocialScale.Domain/
COPY SocialScale.Application/SocialScale.Application.csproj SocialScale.Application/
COPY SocialScale.Infrastructure/SocialScale.Infrastructure.csproj SocialScale.Infrastructure/
COPY SocialScale.Api/SocialScale.Api.csproj SocialScale.Api/
RUN dotnet restore SocialScale.Api/SocialScale.Api.csproj
COPY . .
RUN dotnet publish SocialScale.Api/SocialScale.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "SocialScale.Api.dll"]
