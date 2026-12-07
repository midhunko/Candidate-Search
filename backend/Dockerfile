FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY CandidateSearch.sln ./
COPY src/Domain/Domain.csproj src/Domain/
COPY src/Application/Application.csproj src/Application/
COPY src/Infrastructure/Infrastructure.csproj src/Infrastructure/
COPY src/Persistence/Persistence.csproj src/Persistence/
COPY src/Presentation/CandidateSearch.API/CandidateSearch.API.csproj src/Presentation/CandidateSearch.API/

RUN dotnet restore src/Presentation/CandidateSearch.API/CandidateSearch.API.csproj

COPY src/ src/
RUN dotnet publish src/Presentation/CandidateSearch.API/CandidateSearch.API.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:5151
EXPOSE 5151

ENTRYPOINT ["dotnet", "CandidateSearch.API.dll"]
