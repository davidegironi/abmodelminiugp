# .NET 8.0 Upgrade Report

## Project target framework modifications

| Project name              | Old Target Framework | New Target Framework              | Commits  |
|:--------------------------|:--------------------:|:---------------------------------:|:---------|
| ABModelMiniUGP.csproj      | net472               | net472;netcoreapp3.1;net8.0        | f72ac34e |

## All commits

| Commit ID | Description                                             |
|:----------|:--------------------------------------------------------|
| f72ac34e  | Update ABModelMiniUGP.csproj: frameworks and package refs |
| 37c294ae  | Remove unused references from ABModelMiniUGP.csproj     |
| 1c210fbd  | Commit changes before fixing errors                     |

## Project feature upgrades

### ABModelMiniUGP.csproj

- Added `netcoreapp3.1` and `net8.0` alongside the existing `net472` target.
- Moved the `AvioBrain.LinqDataModel` package reference into an existing `ItemGroup`, removing a redundant `ItemGroup`.
- Removed explicit references to `Microsoft.CSharp`, `System.Data.DataSetExtensions`, `System.Data.Linq`, and `System.Net.Http`.
- Project upgrade validation succeeded. No application logic changes were recorded.

## Next steps

- Build and verify the project against each target framework in the intended environment. No test projects were discovered.
- Note that .NET Core 3.1 is out of support.

## Usage and cost

Token usage and execution cost are not available from the workspace tooling.