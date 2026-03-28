FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY DotNet10.SampleApp.slnx ./
COPY src/DotNet10.SampleApp.Web/DotNet10.SampleApp.Web.csproj src/DotNet10.SampleApp.Web/
COPY tests/DotNet10.SampleApp.Tests/DotNet10.SampleApp.Tests.csproj tests/DotNet10.SampleApp.Tests/
RUN dotnet restore src/DotNet10.SampleApp.Web/DotNet10.SampleApp.Web.csproj

COPY . .
RUN dotnet publish src/DotNet10.SampleApp.Web/DotNet10.SampleApp.Web.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "DotNet10.SampleApp.Web.dll"]
