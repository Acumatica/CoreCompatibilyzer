using System;

using CoreCompatibilyzer.DotNetRuntimeVersion;

namespace CoreCompatibilyzer.DotNetRuntimeVersion
{
	public enum DotNetRuntime
	{
		Undefined = 0,

		// The order of versions is important for comparison purposes. The higher the version, the higher the value of the enum.

		DotNetFramework = 1,

		// .Net Standard versions
		DotNetStandard10,
		DotNetStandard11,
		DotNetStandard12,
		DotNetStandard13,
		DotNetStandard14,
		DotNetStandard15,
		DotNetStandard16,
		DotNetStandard20,
		DotNetStandard21,

		DotNetCore10,
		DotNetCore11,
		DotNetCore20,
		DotNetCore21,
		DotNetCore22,
		DotNetCore30,
		DotNetCore31,
		DotNet5,
		DotNet6,
		DotNet7,
		DotNet8,
		DotNet9,
		DotNet10,
		DotNet11,
	}


	public static class DotNetRuntimeExtension
	{
		public static bool IsDotNetStandard(this DotNetRuntime runtime) =>
			runtime is DotNetRuntime.DotNetStandard10 or DotNetRuntime.DotNetStandard11 or DotNetRuntime.DotNetStandard12 or
					   DotNetRuntime.DotNetStandard13 or DotNetRuntime.DotNetStandard14 or DotNetRuntime.DotNetStandard15 or
					   DotNetRuntime.DotNetStandard16 or DotNetRuntime.DotNetStandard20 or DotNetRuntime.DotNetStandard21;
	}
}
