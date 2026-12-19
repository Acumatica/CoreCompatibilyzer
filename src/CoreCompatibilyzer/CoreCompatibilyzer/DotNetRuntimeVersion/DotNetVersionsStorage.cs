using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Linq;

using CoreCompatibilyzer.Utils.Common;

using Microsoft.CodeAnalysis;

namespace CoreCompatibilyzer.DotNetRuntimeVersion
{
	public sealed class DotNetVersionsStorage
	{
		private readonly DotNetVersionReader _dotNetVersionReader = new();

		// use 1 lock per assembly
		private readonly ConcurrentDictionary<(Guid ProjectID, AssemblyIdentity AssemblyID), object> _assemblyLocks = new();

		// Use simple dictionary for storing runtime versions 
		private readonly Dictionary<(Guid ProjectID, AssemblyIdentity AssemblyID), DotNetRuntime?> _assembliesRunTimeVersions = new();

		public static DotNetVersionsStorage Instance 
		{ 
			get;
		} = new DotNetVersionsStorage();

		private DotNetVersionsStorage()
		{
		}

		public DotNetRuntime? GetDotNetRuntimeVersion(Compilation compilation, Guid projectID)
		{
			// project ID is needed to distinguish assemblies for the same project with multiple target frameworks.
			// Such projects should have different project IDs but same assembly identity
			compilation.ThrowIfNull();

			AssemblyIdentity identity = compilation.Assembly.Identity;
			var cacheKey = (ProjectID: projectID, AssemblyID: identity);

			if (_assembliesRunTimeVersions.TryGetValue(cacheKey, out DotNetRuntime? runtimeVersion))
				return runtimeVersion;

			var assemblyLocker = _assemblyLocks.GetOrAdd(cacheKey, key => new object());

			lock (assemblyLocker) 
			{
				if (_assembliesRunTimeVersions.TryGetValue(cacheKey, out runtimeVersion))
					return runtimeVersion;

				runtimeVersion = _dotNetVersionReader.GetRuntimeVersion(compilation);
				_assembliesRunTimeVersions[cacheKey] = runtimeVersion;

				return runtimeVersion;
			}
		}
	}
}
