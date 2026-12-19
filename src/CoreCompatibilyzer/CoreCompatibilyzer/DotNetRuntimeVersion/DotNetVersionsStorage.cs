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
		private readonly ConcurrentDictionary<Guid, object> _assemblyLocks = new();

		// Use simple dictionary for storing runtime versions 
		private readonly Dictionary<Guid, DotNetRuntime?> _assembliesRunTimeVersions = new();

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

			if (_assembliesRunTimeVersions.TryGetValue(projectID, out DotNetRuntime? runtimeVersion))
				return runtimeVersion;

			var assemblyLocker = _assemblyLocks.GetOrAdd(projectID, key => new object());

			lock (assemblyLocker) 
			{
				if (_assembliesRunTimeVersions.TryGetValue(projectID, out runtimeVersion))
					return runtimeVersion;

				runtimeVersion = _dotNetVersionReader.GetRuntimeVersion(compilation);
				_assembliesRunTimeVersions[projectID] = runtimeVersion;

				return runtimeVersion;
			}
		}
	}
}
