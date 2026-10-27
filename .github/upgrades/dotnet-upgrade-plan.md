# .NET 8.0 Upgrade Plan

## Execution Steps

Execute steps below sequentially one by one in the order they are listed.

1. Validate that the .NET 8.0 SDK required for this upgrade is installed on the machine and if not, help to get it installed.
2. Ensure that the SDK version specified in global.json files is compatible with the .NET 8.0 upgrade.
3. Upgrade `ABModelMiniUGP\ABModelMiniUGP.csproj` to multi-target `net472;netcoreapp3.1;net8.0`.

## Settings

This section contains settings and data used by execution steps.

### Excluded projects

No projects are excluded.

### Project upgrade details

#### ABModelMiniUGP\ABModelMiniUGP.csproj modifications

Project properties changes:
- Change the target framework from `net472` to `net472;netcoreapp3.1;net8.0`.

Other changes:
- Preserve the existing .NET Framework 4.7.2 target while adding .NET Core 3.1 and .NET 8.0 targets. .NET Core 3.1 is out of support.