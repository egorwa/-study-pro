FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/StudyPro/StudyPro.csproj src/StudyPro/
RUN dotnet restore src/StudyPro/StudyPro.csproj

COPY src/StudyPro/ src/StudyPro/
WORKDIR /src/src/StudyPro
RUN dotnet publish StudyPro.csproj --configuration Release --output /app/publish --no-restore /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
ENV ASPNETCORE_URLS=http://0.0.0.0:10000
EXPOSE 10000

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "StudyPro.dll"]
