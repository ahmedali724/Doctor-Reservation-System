FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Doctor-Reservation-System/Doctor-Reservation-System.csproj Doctor-Reservation-System/
RUN dotnet restore Doctor-Reservation-System/Doctor-Reservation-System.csproj

COPY . .
WORKDIR /src/Doctor-Reservation-System
RUN dotnet publish Doctor-Reservation-System.csproj -c Release -o /app/publish --no-restore

RUN ls /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

VOLUME ["/app/wwwroot/uploads/DoctorImages"]

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

ENTRYPOINT ["dotnet", "Doctor-Reservation-System.dll"]