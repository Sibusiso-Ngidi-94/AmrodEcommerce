
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["AmrodEcommerce.Web/AmrodEcommerce.Web.csproj", "AmrodEcommerce.Web/"]
RUN dotnet restore "AmrodEcommerce.Web/AmrodEcommerce.Web.csproj"

COPY . .
WORKDIR "/src/AmrodEcommerce.Web"
RUN dotnet build "AmrodEcommerce.Web.csproj" -c Release -o /app/build


FROM build AS publish
RUN dotnet publish "AmrodEcommerce.Web.csproj" -c Release -o /app/publish /p:UseAppHost=false


FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

RUN addgroup --system appgroup && adduser --system --ingroup appgroup appuser
USER appuser

COPY --from=publish /app/publish .

EXPOSE 80
EXPOSE 443

ENTRYPOINT ["dotnet", "AmrodEcommerce.Web.dll"]
