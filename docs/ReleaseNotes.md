# CoreCompatibilyzer Release Notes
This document provides information about fixes, enhancements, and key features that are available in CoreCompatibilyzer.

## CoreCompatibilyzer 1.2.0 (Current): December 22, 2026
CoreCompatibilyzer 1.2.0 provides the bugfixes and platform updates described in this section, as well as the features described below for previous versions of CoreCompatibilyzer. 
Most of the fixes in this release have been ported from the Acuminator banned API analyzer, which shares its analysis engine with CoreCompatibilyzer.

### Announcements
CoreCompatibilyzer 1.2.0 drops the support of **Visual Studio 2022**, and early versions of **Visual Studio 2026**. The analyzer requires **Visual Studio 2026** version **18.9** or later. 
The Visual Studio extension is now available only for **Visual Studio 2026**.

### New Features
CoreCompatibilyzer 1.2.0 introduces the following new features:
- A new optional command line argument `--timeout` allows you to specify timeout in seconds for the analysis of projects. If the timeout is exceeded, 
the analysis of the currently validated project will be cancelled. By default, the timeout is not set.
- The console runner now supports a non-interactive mode, which is useful for CI/CD pipelines. In this mode, the console runner does not prompt for user input and exits 
with a non-zero exit code if any banned APIs are found. The non-interactive mode can be enabled by using the `--non-interactive` command-line flag.

### Platform Updates and Breaking Changes
CoreCompatibilyzer 1.2.0 includes the following updates:
- The console runner now targets .Net 10.
- The console runner was renamed to `CoreCompatibilyzer.Runner` to indicate that the runner is not based on .Net Framework.
- The Roslyn packages have been updated to version 5.9.0, and the C# language version has been increased to 13.0.
- The console runner no longer uses MSBuildLocator to find MSBuild. MSBuild is now located and registered automatically by the `Microsoft.CodeAnalysis.Workspaces.Msbuild` package. 
The `--msBuildPath` option was removed from the console runner and documentation.
- Vulnerable and deprecated NuGet packages have been removed or updated.
- Values of non-zero exit codes have been changed. The console runner now exits with: 
   - `1` if the analysis of one or multiple projects was cancelled by timeout. 
   - `2` if any banned APIs are found.
   - `3` if the project was cancelled by the user.
   - `4` if the analysis failed because of a runtime error.

### Code Fixes
CoreCompatibilyzer 1.2.0 contains the following code fixes:
- The analysis of inherited APIs has been fixed. A type that derives from a banned API is now reported at every use of that type, not only at its declaration. **Because of this fix, 
the analysis of an unchanged code source can report more APIs than in the previous version.**
- File-scoped namespace declarations, such as `namespace MyCompany.MyProduct;`, are no longer reported as uses of the namespace they declare. Previously, the analysis results depended on 
whether a namespace was declared in the file-scoped form or in the block-scoped form.
- Added handling of unresolved symbols which Roslyn reports as `ErrorTypeSymbol`. Previously, CoreCompatibilyzer reported a runtime error when it encountered such symbols.
- The calculation of the target framework version has been improved. CoreCompatibilyzer now can determine the target .Net runtime version from the preprocessor symbols added to the project by MSBuild. 
This fix allows CoreCompatibilyzer to analyze projects that previously were reported as having runtime errors because of the inability to determine project's target runtime.
- The analysis of calls that cannot be resolved to a single API has been fixed. When a call site is ambiguous, inaccessible, or cannot be resolved because of a missing reference, 
CoreCompatibilyzer now selects the overload that matches the number of arguments at the call site instead of an arbitrary candidate. This affects mostly the analysis of code sources that do not compile, 
which is a common scenario for the solutions that have not been migrated yet.
- An empty line in the data files with banned APIs and allowed APIs no longer stops the analysis. Previously, a single empty line prevented CoreCompatibilyzer from reporting any API.
- Diagnostics reported on generic names no longer lose their location in the source code.
- The retrieval of the API data is now cancelled correctly when the analysis is cancelled.
- A potential null dereference in the comparison of two APIs has been fixed.
- The support for projects targeting multiple .Net runtimes has been improved. CoreCompatibilyzer now analyzes all target frameworks of a project instead of only the first one.
- CoreCompatibilyzer now supports analysis of more .Net runtimes.
- Updated the list of banned APIs incompatible with .Net Core 2.2. Several APIs were incorrectly considered missing in .Net Core 2.2.

## CoreCompatibilyzer 1.1.0: January 31, 2025
CoreCompatibilyzer 1.1.0 provides the new features and bugfixes described in this section, as well as the features described below for previous versions of CoreCompatibilyzer.

### New Features
CoreCompatibilyzer 1.1.0 introduces the following new features: 
- A way of grouping reported APIs by source files that contain the reported calls to incorrect APIs.
- Support of ARM64 architecture in a Visual Studio extension.

### Code Fixes
CoreCompatibilyzer 1.1.0 contains the following code fixes:
- Incorrectly banned APIs have been removed from the list of banned APIs incompatible with .Net Core 2.2.
- The analysis of extension methods that were not recognized as banned APIs has been fixed.
- Support for the analysis of conditional access expressions (like `obj?.Member`) has been added.
- The analysis of the member access expression has been fixed; CoreCompatibilyzer now analyzes the type of the accessed expression.
- The analysis of array type symbols has been fixed.
- The `.editorconfig` file has been added to the CoreCompatibilyzer project to enforce a consistent code style.
- CoreCompatibilyzer code has been refactored to improve performance and readability.


## CoreCompatibilyzer 1.0.0: September 1, 2023
CoreCompatibilyzer 1.0.0 is the initial release. It introduces the following features.

### Diagnostics
CoreCompatibilyzer finds uses of .Net Framework APIs that are incompatible with .Net Core 2.2 and reports them with one of the diagnostics described below.

| Code   | Short Description                                       | Type  | Code Fix  |
| ------ | ------------------------------------------------------- | ----- | --------- |
| [CoreCompat1001](diagnostics/CoreCompat1001.md) | The reported API is missing in the .Net Core 2.2 runtime. | Error | Unavailable |
| [CoreCompat1002](diagnostics/CoreCompat1002.md) | The underlined API is not portable to .Net Core 2.2 runtime because the API is obsolete. | Error | Unavailable |

### Visual Studio Extension
CoreCompatibilyzer provides an extension for Visual Studio to see analyzer alerts directly in the code editor. 

### Console Runner 
CoreCompatibilyzer provides a console runner to run the analysis from the command line for the entire solution or project manually or in CI scripts. The console runner also provides advanced options for the report formatting style and output format.
You can use a variety of command-line arguments to configure the reporting and output. You can run `--help` to see the available options and their descriptions in the console window.
