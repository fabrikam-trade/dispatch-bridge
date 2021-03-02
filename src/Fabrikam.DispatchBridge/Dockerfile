FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /repo
COPY nuget.config ./
COPY packages/ packages/
COPY src/Fabrikam.DispatchBridge/ src/Fabrikam.DispatchBridge/
RUN dotnet publish src/Fabrikam.DispatchBridge -c Release -o /out

FROM mcr.microsoft.com/dotnet/runtime:6.0
WORKDIR /app
COPY --from=build /out .
ENTRYPOINT ["dotnet", "Fabrikam.DispatchBridge.dll"]
