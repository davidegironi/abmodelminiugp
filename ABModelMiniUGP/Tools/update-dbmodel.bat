@echo off
setlocal
pushd "%~dp0"

if not exist config.update-dbmodel-secret.bat (
  echo Missing Tools\config.update-dbmodel-secret.bat. Copy the example config and set CONFIGSTRINGSECRET.
  popd
  exit /b 1
)
call config.update-dbmodel-secret.bat
if not defined CONFIGSTRINGSECRET (
  echo CONFIGSTRINGSECRET is not set.
  popd
  exit /b 1
)

rem Set TARGETFRAMEWORK=netcoreapp3.1 to scaffold with EF Core 5 instead of EF Core 8.
if not defined TARGETFRAMEWORK set TARGETFRAMEWORK=net8.0
set PROJECT=%~dp0..\ABModelMiniUGP.csproj

dotnet ef dbcontext scaffold "%CONFIGSTRINGSECRET%" Microsoft.EntityFrameworkCore.SqlServer ^
  --project "%PROJECT%" --startup-project "%PROJECT%" --framework "%TARGETFRAMEWORK%" ^
  --use-database-names --context DataClasses_ugpDataContext ^
  --namespace AB.ModelMini.UGP.Entity --context-namespace AB.ModelMini.UGP.Entity ^
  --context-dir Entity\Context --output-dir Entity\Models ^
  --no-onconfiguring --force
set EXITCODE=%ERRORLEVEL%

popd
exit /b %EXITCODE%
