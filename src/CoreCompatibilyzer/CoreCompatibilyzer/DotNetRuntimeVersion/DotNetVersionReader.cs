using System;
using System.Collections.Generic;
using System.Linq;

using CoreCompatibilyzer.Constants;
using CoreCompatibilyzer.Utils.Common;

using Microsoft.CodeAnalysis;

namespace CoreCompatibilyzer.DotNetRuntimeVersion
{
	public class DotNetVersionReader
	{
		private static readonly char[] _versionSeparators = new[] { ',' };
		private static readonly Dictionary<string, DotNetRuntime> _dotNetCoreVersions = new(StringComparer.OrdinalIgnoreCase)
		{
			{ "1.0", DotNetRuntime.DotNetCore10 },
			{ "1.1", DotNetRuntime.DotNetCore11 },
			{ "2.0", DotNetRuntime.DotNetCore20 },
			{ "2.1", DotNetRuntime.DotNetCore21 },
			{ "2.2", DotNetRuntime.DotNetCore22 },
			{ "3.0", DotNetRuntime.DotNetCore30 },
			{ "3.1", DotNetRuntime.DotNetCore31 },
			{ "5.0", DotNetRuntime.DotNet5 },
			{ "6.0", DotNetRuntime.DotNet6 },
			{ "7.0", DotNetRuntime.DotNet7 },
			{ "8.0", DotNetRuntime.DotNet8 },
			{ "9.0", DotNetRuntime.DotNet9 },
			{ "10.0", DotNetRuntime.DotNet10 },
			{ "11.0", DotNetRuntime.DotNet11 },
		};

		private static readonly Dictionary<string, DotNetRuntime> _dotNetStandardVersions = new(StringComparer.OrdinalIgnoreCase)
		{
			{ "1.0", DotNetRuntime.DotNetStandard10 },
			{ "1.1", DotNetRuntime.DotNetStandard11 },
			{ "1.2", DotNetRuntime.DotNetStandard12 },
			{ "1.3", DotNetRuntime.DotNetStandard13 },
			{ "1.4", DotNetRuntime.DotNetStandard14 },
			{ "1.5", DotNetRuntime.DotNetStandard15 },
			{ "1.6", DotNetRuntime.DotNetStandard16 },
			{ "2.0", DotNetRuntime.DotNetStandard20 },
			{ "2.1", DotNetRuntime.DotNetStandard21 },
		};


		/// <summary>
		/// (Immutable) The .Net preprocessor symbols added by MSBuild mapped to .Net runtime versions.
		/// </summary>
		/// <remarks>
		/// The mapping is taken from this documentation:
		/// https://learn.microsoft.com/en-us/dotnet/standard/frameworks#preprocessor-symbols
		/// </remarks>
		private static readonly Dictionary<string, DotNetRuntime> _dotNetPreprocessorSymbols = new(StringComparer.OrdinalIgnoreCase)
		{
			{ "NETFRAMEWORK"  , DotNetRuntime.DotNetFramework },
			{ "NET481"		  , DotNetRuntime.DotNetFramework },
			{ "NET48"		  , DotNetRuntime.DotNetFramework },
			{ "NET472"		  , DotNetRuntime.DotNetFramework },
			{ "NET471"		  , DotNetRuntime.DotNetFramework },
			{ "NET47"		  , DotNetRuntime.DotNetFramework },
			{ "NET462"		  , DotNetRuntime.DotNetFramework },
			{ "NET461"		  , DotNetRuntime.DotNetFramework },
			{ "NET46"		  , DotNetRuntime.DotNetFramework },
			{ "NET452"		  , DotNetRuntime.DotNetFramework },
			{ "NET451"		  , DotNetRuntime.DotNetFramework },
			{ "NET45"		  , DotNetRuntime.DotNetFramework },
			{ "NET40"		  , DotNetRuntime.DotNetFramework },
			{ "NET35"		  , DotNetRuntime.DotNetFramework },
			{ "NET20"		  , DotNetRuntime.DotNetFramework },

			{ "NETSTANDARD2_1", DotNetRuntime.DotNetStandard21 },
			{ "NETSTANDARD2_0", DotNetRuntime.DotNetStandard20 },
			{ "NETSTANDARD1_6", DotNetRuntime.DotNetStandard16 },
			{ "NETSTANDARD1_5", DotNetRuntime.DotNetStandard15 },
			{ "NETSTANDARD1_4", DotNetRuntime.DotNetStandard14 },
			{ "NETSTANDARD1_3", DotNetRuntime.DotNetStandard13 },
			{ "NETSTANDARD1_2", DotNetRuntime.DotNetStandard12 },
			{ "NETSTANDARD1_1", DotNetRuntime.DotNetStandard11 },
			{ "NETSTANDARD1_0", DotNetRuntime.DotNetStandard10 },

			{ "NET11_0"		  , DotNetRuntime.DotNet11 },
			{ "NET10_0"		  , DotNetRuntime.DotNet10 },
			{ "NET9_0"		  , DotNetRuntime.DotNet9 },
			{ "NET8_0"		  , DotNetRuntime.DotNet8 },
			{ "NET7_0"		  , DotNetRuntime.DotNet7 },
			{ "NET6_0"		  , DotNetRuntime.DotNet6 },
			{ "NET5_0"		  , DotNetRuntime.DotNet5 },

			{ "NETCOREAPP3_1" , DotNetRuntime.DotNetCore31 },
			{ "NETCOREAPP3_0" , DotNetRuntime.DotNetCore30 },
			{ "NETCOREAPP2_2" , DotNetRuntime.DotNetCore22 },
			{ "NETCOREAPP2_1" , DotNetRuntime.DotNetCore21 },
			{ "NETCOREAPP2_0" , DotNetRuntime.DotNetCore20 },
			{ "NETCOREAPP1_1" , DotNetRuntime.DotNetCore11 },
			{ "NETCOREAPP1_0" , DotNetRuntime.DotNetCore10 },
		};

		private const string DotNetFrameworkPrefix = ".NETFramework";
		private const string DotNetCorePrefix = ".NETCoreApp";
		private const string DotNetStandardPrefix = ".NETStandard";
		private const string VersionPrefix = "Version=v";

		public DotNetRuntime? GetRuntimeVersion(Compilation compilation)
		{
			var runtimeVersionFromTargetFrameworkAttributes = TryGetRuntimeVersionFromTargetFrameworkAttributes(compilation.ThrowIfNull());
			return runtimeVersionFromTargetFrameworkAttributes ?? TryGetTargetFrameworkFromPreprocessorSymbols(compilation);
		}

		private DotNetRuntime? TryGetRuntimeVersionFromTargetFrameworkAttributes(Compilation compilation)
		{
			var targetFrameworkAttribute = compilation.GetTypeByMetadataName(TypeNames.TargetFrameworkAttribute);

			if (targetFrameworkAttribute == null)
				return null;

			var assemblyAttributes = compilation.Assembly.GetAttributes();

			if (assemblyAttributes.IsDefaultOrEmpty)
				return null;

			var targetFrameworkAttributeInfos = assemblyAttributes.Where(a => targetFrameworkAttribute.Equals(a.AttributeClass, SymbolEqualityComparer.Default));

			var parsedVersions = targetFrameworkAttributeInfos.Select(TryParseTargetFrameworkAttribute)
															  .Where(parsedVersion => parsedVersion != null)
															  .Select(parsedVersions => parsedVersions!.Value);

			DotNetRuntime? minSupportedVersion = GetMinVersionFromVersions(parsedVersions);
			return minSupportedVersion;
		}

		private DotNetRuntime? TryParseTargetFrameworkAttribute(AttributeData targetFrameworkAttributeInfo)
		{
			var constructorArgs = targetFrameworkAttributeInfo.ConstructorArguments;

			if (constructorArgs.IsDefaultOrEmpty)
				return null;

			var frameworkVersionConstructorArg = constructorArgs[0];

			if (frameworkVersionConstructorArg.Kind != TypedConstantKind.Primitive || frameworkVersionConstructorArg.Value is not string targetFrameworkVersion) 
				return null;

			return TryParseTargetFrameworkString(targetFrameworkVersion);
		}

		private DotNetRuntime? TryParseTargetFrameworkString(string rawTargetFrameworkVersion)
		{
			if (rawTargetFrameworkVersion.IsNullOrWhiteSpace())
				return null;

			var versionParts = rawTargetFrameworkVersion.Split(_versionSeparators, StringSplitOptions.RemoveEmptyEntries);

			if (versionParts.Length != 2)
				return null;

			var (runtimeType, runtimeRawVersion) = (versionParts[0], versionParts[1]);

			if (!runtimeRawVersion.StartsWith(VersionPrefix))
				return null;

			switch (runtimeType)
			{
				case DotNetFrameworkPrefix:
					return DotNetRuntime.DotNetFramework;

				case DotNetStandardPrefix:
					string trimmedDotNetStandardVersion = runtimeRawVersion.Substring(VersionPrefix.Length);
					return _dotNetStandardVersions.TryGetValue(trimmedDotNetStandardVersion, out var dotNetStandardRuntimeVersion)
						? dotNetStandardRuntimeVersion
						: null;

				case DotNetCorePrefix:
					string trimmedDotNetCoreVersion = runtimeRawVersion.Substring(VersionPrefix.Length);
					return _dotNetCoreVersions.TryGetValue(trimmedDotNetCoreVersion, out var coreRuntimeVersion)
						? coreRuntimeVersion
						: null;

				default:
					return null;
			}
		}
	
		private DotNetRuntime? TryGetTargetFrameworkFromPreprocessorSymbols(Compilation compilation)
		{
			var syntaxTree = compilation.SyntaxTrees.FirstOrDefault();

			if (syntaxTree == null)
				return null;

			var preprocessorSymbolNames = syntaxTree.Options.PreprocessorSymbolNames;
			var parsedVersions = ParseDotNetVersionsFromPreprocessorSymbols(preprocessorSymbolNames);

			DotNetRuntime? minSupportedVersion = GetMinVersionFromVersions(parsedVersions);
			return minSupportedVersion;
		}

		private IEnumerable<DotNetRuntime> ParseDotNetVersionsFromPreprocessorSymbols(IEnumerable<string> allPreprocessorSymbolNames)
		{
			foreach (string preprocessorSymbolName in allPreprocessorSymbolNames)
			{
				// filter out symbols that are not related to .NET versions or are not the minimum version symbols
				if (!preprocessorSymbolName.Contains("NET", StringComparison.OrdinalIgnoreCase) ||
					preprocessorSymbolName.Contains("_OR_GREATER", StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}

				if (_dotNetPreprocessorSymbols.TryGetValue(preprocessorSymbolName, out var dotNetRuntimeVersion))
				{
					yield return dotNetRuntimeVersion;
				}
			}
		}

		private DotNetRuntime? GetMinVersionFromVersions(IEnumerable<DotNetRuntime> versions)
		{
			DotNetRuntime? minSupportedVersion = null;

			foreach (DotNetRuntime version in versions)
			{
				if (minSupportedVersion == null || DotNetRunTimeComparer.Instance.Compare(minSupportedVersion.Value, version) > 0)
					minSupportedVersion = version;
			}

			return minSupportedVersion;
		}
	}
}
