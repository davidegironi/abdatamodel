# .NET 8.0 Upgrade Plan

## Execution Steps

Execute steps below sequentially one by one in the order they are listed.

1. Validate that a .NET 8.0 SDK required for this upgrade is installed on the machine and if not, help to get it installed.
2. Ensure that the SDK version specified in global.json files is compatible with the .NET 8.0 upgrade.
3. Upgrade `ABDataModel/ABDataModel.csproj`.
4. Upgrade `ABDataModelSampleModelEFFramework/ABDataModelSampleModelEFFramework.csproj`.
5. Upgrade `ABDataLoggedModel/ABDataLoggedModel.csproj`.
6. Upgrade `ABDataModelSampleModelExtra/ABDataModelSampleModelExtra.csproj`.
7. Upgrade `ABDataModelSampleModelExtCall_SEM1/ABDataModelSampleModelExtCall_SEM1.csproj`.
8. Upgrade `ABDataModelSampleModel/ABDataModelSampleModel.csproj`.
9. Upgrade `ABDataModelSampleModelEFCore/ABDataModelSampleModelEFCore.csproj`.
10. Upgrade `ABDataModelSampleModelExtra.Test/ABDataModelSampleModelExtra.Test.csproj`.
11. Upgrade `ABDataModelSampleModel.Test/ABDataModelSampleModel.Test.csproj`.

Test project discovery did not return results, so no test-run step is included at this stage.

## Settings

This section contains settings and data used by execution steps.

### Excluded projects

No projects are excluded.

### Aggregate NuGet packages modifications across all projects

| Package Name                              | Current Version | New Version | Description                                      |
|:------------------------------------------|:---------------:|:-----------:|:-------------------------------------------------|
| EntityFramework                           | 6.0.0           | 6.5.2       | Recommended update; deprecated package notice   |
| Microsoft.EntityFrameworkCore.SqlServer   | 5.0.0           | 8.0.33      | Recommended update compatible with .NET 8       |
| Microsoft.EntityFrameworkCore.Tools        | 5.0.0           | 8.0.33      | Recommended update compatible with .NET 8       |
| MSTest.TestAdapter                         | 1.4.0           | 4.5.2       | Replacement recommended for deprecated package |
| MSTest.TestFramework                       | 1.4.0           | 4.5.2       | Replacement recommended for deprecated package |
| System.Configuration.ConfigurationManager | 5.0.0           | 8.0.1       | Recommended update compatible with .NET 8       |

### Project upgrade details

#### `ABDataModel/ABDataModel.csproj` modifications

Project properties changes:
- Keep target frameworks `net472;netcoreapp3.1;net8.0` (the analysis reports a duplicate `net8.0` recommendation; do not duplicate the target).

NuGet packages changes:
- Update `EntityFramework` from `6.0.0` to `6.5.2`.

#### `ABDataModelSampleModelEFFramework/ABDataModelSampleModelEFFramework.csproj` modifications

Project properties changes:
- Change target framework `net472` to `net472;netcoreapp3.1;net8.0`, preserving the existing .NET Framework target while adding the requested targets.

NuGet packages changes:
- Update `EntityFramework` from `6.0.0` to `6.5.2`.

#### `ABDataLoggedModel/ABDataLoggedModel.csproj` modifications

Project properties changes:
- Keep target frameworks `net472;netcoreapp3.1;net8.0` (the analysis reports a duplicate `net8.0` recommendation; do not duplicate the target).

#### `ABDataModelSampleModelExtra/ABDataModelSampleModelExtra.csproj` modifications

Project properties changes:
- Keep target frameworks `net472;netcoreapp3.1;net8.0` (the analysis reports a duplicate `net8.0` recommendation; do not duplicate the target).

NuGet packages changes:
- Update `EntityFramework` from `6.0.0` to `6.5.2`.

#### `ABDataModelSampleModelExtCall_SEM1/ABDataModelSampleModelExtCall_SEM1.csproj` modifications

Project properties changes:
- Keep target frameworks `net472;netcoreapp3.1;net8.0` (the analysis reports a duplicate `net8.0` recommendation; do not duplicate the target).

#### `ABDataModelSampleModel/ABDataModelSampleModel.csproj` modifications

Project properties changes:
- Keep target frameworks `net472;netcoreapp3.1;net8.0` (the analysis reports a duplicate `net8.0` recommendation; do not duplicate the target).

#### `ABDataModelSampleModelEFCore/ABDataModelSampleModelEFCore.csproj` modifications

Project properties changes:
- Keep target frameworks `netcoreapp3.1;net8.0` (the analysis reports a duplicate `net8.0` recommendation; do not duplicate the target).

NuGet packages changes:
- Update `System.Configuration.ConfigurationManager` from `5.0.0` to `8.0.1`.
- Update `Microsoft.EntityFrameworkCore.SqlServer` from `5.0.0` to `8.0.33`.
- Update `Microsoft.EntityFrameworkCore.Tools` from `5.0.0` to `8.0.33`.

#### `ABDataModelSampleModelExtra.Test/ABDataModelSampleModelExtra.Test.csproj` modifications

Project properties changes:
- Keep target frameworks `net472;netcoreapp3.1;net8.0` (the analysis reports a duplicate `net8.0` recommendation; do not duplicate the target).

NuGet packages changes:
- Update `MSTest.TestAdapter` from `1.4.0` to `4.5.2`.
- Update `MSTest.TestFramework` from `1.4.0` to `4.5.2`.

#### `ABDataModelSampleModel.Test/ABDataModelSampleModel.Test.csproj` modifications

Project properties changes:
- Keep target frameworks `net472;netcoreapp3.1;net8.0` (the analysis reports a duplicate `net8.0` recommendation; do not duplicate the target).

NuGet packages changes:
- Update `EntityFramework` from `6.0.0` to `6.5.2`.
- Update `MSTest.TestAdapter` from `1.4.0` to `4.5.2`.
- Update `MSTest.TestFramework` from `1.4.0` to `4.5.2`.
