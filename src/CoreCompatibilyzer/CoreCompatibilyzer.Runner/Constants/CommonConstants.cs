using System;
using System.Collections.Generic;
using System.Linq;

namespace CoreCompatibilyzer.Runner.Constants
{
	internal static class CommonConstants
	{
		private const uint WaitAsyncMaxSupportedTimeoutInMilliseconds = 0xfffffffe;
		public const int MaxSupportedTimeoutInSeconds = (int) (WaitAsyncMaxSupportedTimeoutInMilliseconds / 1000);
		public const string MaxSupportedTimeoutInSecondsString = "4294967";

		public const string ProjectFileExtension = ".csproj";
		public const string SolutionFileExtension = ".sln";
	}
}
