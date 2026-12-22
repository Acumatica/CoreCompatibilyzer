using System;

namespace CoreCompatibilyzer.Runner
{
	/// <summary>
	/// Run result
	/// </summary>
	internal enum RunResult
	{
		/// <summary>
		/// The run finished successfully.
		/// </summary>
		Success = 0,

		/// <summary>
		/// Project analysis was cancelled by timeout.
		/// </summary>
		CancelledByTimeout = 1,

		/// <summary>
		/// The run finished successfully but the analyzed code source did not pass the validation.
		/// </summary>
		RequirementsNotMet = 2,

		/// <summary>
		/// The run was cancelled.
		/// </summary>
		Cancelled = 3,

		/// <summary>
		/// The run was interrupted by a runtime error.
		/// </summary>
		RunTimeError = 4
	}

	/// <summary>
	/// The helper class for <see cref="RunResult"/>.
	/// </summary>
	internal static class RunResultHelper
	{
		public static bool IsError(this RunResult result) =>
			result is not (RunResult.Success or RunResult.Cancelled or RunResult.CancelledByTimeout);

		public static bool IsCancelled(this RunResult result) => result is RunResult.Cancelled or RunResult.CancelledByTimeout;

		public static RunResult Combine(this RunResult x, RunResult y) =>
		   x >= y ? x : y;

		public static int ToExitCode(this RunResult result) => (int)result;
	}
}
