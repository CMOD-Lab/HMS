# Multi-stage build for the HMS_Container application (.NET Framework 4.5.2,
# ASP.NET Web Forms, classic .csproj with IIS).
# The job-named runtime image (mcr.microsoft.com/dotnet/framework/aspnet:4.5.2) is
# kept as the runtime base: the 4.5.x tags were retired from MCR, so this image
# requires the Windows Server 2022 (IIS 10.0) base it ships on; see the report.
# The 4.8 SDK image builds the net452 project (it supports the .NET Framework
# targets this project uses); the 4.5.x SDK images do not exist on MCR.

FROM mcr.microsoft.com/dotnet/framework/sdk:4.8-windowsservercore-ltsc2022 AS build
WORKDIR /src
COPY Code/ ./Code/
RUN msbuild "Code/DBProject/Clinic Management System.csproj" /p:Configuration=Release /p:Platform=AnyCPU /v:minimal /nologo && del /s /q "Code\\DBProject\\bin\\*.pdb"

FROM mcr.microsoft.com/dotnet/framework/aspnet:4.5.2 AS runtime
WORKDIR /inetpub/wwwroot
ENV ASPNETCORE_ENVIRONMENT=Production
# Application binaries (built Release in the build stage).
COPY --from=build /src/Code/DBProject/bin /inetpub/wwwroot/bin
# Static assets (css/js/fonts/images).
COPY --from=build /src/Code/DBProject/assets /inetpub/wwwroot/assets
# Web configuration (contains the Release-equivalent settings: no debug, no file
# logging; the database connection string is read from DB_CONNECTION_STRING).
COPY --from=build /src/Code/DBProject/Web.config /inetpub/wwwroot/Web.config
COPY --from=build /src/Code/DBProject/ApplicationInsights.config /inetpub/wwwroot/ApplicationInsights.config
# Web Forms content files (compiled source is excluded; the compiled .cs files
# would not be needed at runtime and would otherwise be served as static text).
COPY --from=build /src/Code/DBProject/SignUp.aspx /inetpub/wwwroot/SignUp.aspx
COPY --from=build /src/Code/DBProject/Admin/*.aspx /inetpub/wwwroot/Admin/
COPY --from=build /src/Code/DBProject/Admin/*.Master /inetpub/wwwroot/Admin/
COPY --from=build /src/Code/DBProject/Doctor/*.aspx /inetpub/wwwroot/Doctor/
COPY --from=build /src/Code/DBProject/Doctor/*.Master /inetpub/wwwroot/Doctor/
COPY --from=build /src/Code/DBProject/Patient/*.aspx /inetpub/wwwroot/Patient/
COPY --from=build /src/Code/DBProject/Patient/*.Master /inetpub/wwwroot/Patient/
EXPOSE 80
