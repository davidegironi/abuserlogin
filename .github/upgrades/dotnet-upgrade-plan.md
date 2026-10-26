# .NET 8.0 Upgrade Plan

## Execution Steps

Execute steps below sequentially one by one in the order they are listed.

1. Validate that a .NET 8.0 SDK required for this upgrade is installed on the machine and, if not, help to get it installed.
2. Ensure that the SDK version specified in global.json files is compatible with the .NET 8.0 upgrade.
3. Upgrade `IABUserLogin/IABUserLogin.csproj` (retain the requested existing target frameworks; do not duplicate `net8.0`).
4. Upgrade `ABUserLoginFaker/ABUserLoginFaker.csproj` (retain the requested existing target frameworks; do not duplicate `net8.0`).
5. Upgrade `ABUserLoginFormSample/ABUserLoginFormSample.csproj` to support the requested .NET Core 3.1 and .NET 8 targets alongside .NET Framework 4.7.2, using the Windows Forms framework settings required by the reference project.
6. Upgrade `ABUserLogin.Debug/ABUserLogin.Debug.csproj` to support the requested .NET Core 3.1 and .NET 8 targets alongside .NET Framework 4.7.2, with framework-specific configuration references.

## Settings

This section contains settings and data used by execution steps.

### Excluded projects

No projects are excluded.

### Aggregate NuGet packages modifications across all projects

| Package Name                              | Current Version | New Version                                      | Description                                                     |
|:------------------------------------------|:---------------:|:-------------------------------------------------|:----------------------------------------------------------------|
| System.Configuration.ConfigurationManager | Not referenced  | 6.0.0 (netcoreapp3.1); 8.0.1 (net8.0)           | Add conditionally for the Debug app, following ABUtils configuration project versions. |

### Project upgrade details

#### IABUserLogin/IABUserLogin.csproj modifications

Project properties changes:
- Keep `TargetFrameworks` as `net472;netcoreapp3.1;net8.0`. These requested targets are already present; do not append a duplicate target.

NuGet packages changes:
- None. This interface project has no NuGet package dependencies.

#### ABUserLoginFaker/ABUserLoginFaker.csproj modifications

Project properties changes:
- Keep `TargetFrameworks` as `net472;netcoreapp3.1;net8.0`. These requested targets are already present; do not append a duplicate target.

NuGet packages changes:
- None identified. Preserve the existing project reference to `IABUserLogin`.

#### ABUserLoginFormSample/ABUserLoginFormSample.csproj modifications

Project properties changes:
- Change target frameworks from `net472` to `net472;netcoreapp3.1;net8.0-windows`.
- Enable Windows Forms for the .NET Core 3.1 and .NET 8 Windows targets, following the conditional `UseWindowsForms` pattern in `ABUtilsUI.csproj`.
- Preserve the existing .NET Framework Windows Forms reference and project reference to `IABUserLogin`.

NuGet packages changes:
- None identified.

#### ABUserLogin.Debug/ABUserLogin.Debug.csproj modifications

Project properties changes:
- Change target frameworks from `net472` to `net472;netcoreapp3.1;net8.0`.

NuGet packages changes:
- Add `System.Configuration.ConfigurationManager` version `6.0.0` only for `netcoreapp3.1` and version `8.0.1` only for `net8.0`, matching `ABUtilsConfiguration.csproj`.
- Keep the framework assembly reference `System.configuration` for `net472`.
- Preserve the existing project reference to `IABUserLogin`.