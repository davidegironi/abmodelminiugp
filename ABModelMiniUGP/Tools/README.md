# Regenerating the EF Core model

The model is scaffolded from the `abs_ugp` SQL Server database into `Entity/Models` and `Entity/Context`, matching the layout of the sample project.

1. Install the EF CLI matching the scaffolding target: `dotnet tool install --global dotnet-ef --version 8.0.32` for `net8.0`, or `dotnet tool install --global dotnet-ef --version 5.0.0` for `netcoreapp3.1`.
2. Copy `config.update-dbmodel-secret.example.bat` to `config.update-dbmodel-secret.bat` and set `CONFIGSTRINGSECRET` to a connection string for `abs_ugp`. The secret file is ignored by Git.
3. Run `update-dbmodel.bat` from any working directory. It defaults to `net8.0`; set `TARGETFRAMEWORK=netcoreapp3.1` to scaffold with EF Core 5 instead.

The context is scaffolded with `--no-onconfiguring`. Its separate `DataClasses_ugpDataContext.Configuration.cs` file retains the string constructor and app-settings fallback and is not overwritten by scaffolding. EF Core is used for all targets; the `net472` target uses EF Core 3.1.32.
