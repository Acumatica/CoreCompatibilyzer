using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using CoreCompatibilyzer.Runner.Input;
using CoreCompatibilyzer.Utils.Common;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.MSBuild;

using Serilog;

namespace CoreCompatibilyzer.Runner.Analysis;

/// <summary>
/// A solution analysis runner that does preparatory work - register MSBuild, load solution for analysis and calls analyzer.
/// </summary>
internal class SolutionAnalysisRunner
{
	public async Task<RunResult> RunAnalysisAsync(AppAnalysisContext analysisContext, CancellationToken cancellationToken)
	{
		analysisContext.ThrowIfNull();

		if (cancellationToken.IsCancellationRequested)
			return RunResult.Cancelled;

		RunResult runResult = RunResult.Success;
		bool hasErrors = false;

		try
		{
			cancellationToken.ThrowIfCancellationRequested();

			runResult = await LoadAndAnalyzeCodeSourceAsync(analysisContext, cancellationToken);
		}
		catch (OperationCanceledException cancellationException)
		{
			Log.Warning("The validation of \"{CodeSourcePath}\" for compatibility with .Net Core was cancelled.", analysisContext.CodeSource.Location);
			Log.Debug(cancellationException, "Cancellation exception details");
			runResult = RunResult.Cancelled;
		}
		catch (Exception exception)
		{
			Log.Error(exception, "An error happened during the analysis of \"{CodeSourcePath}\" for compatibility with .Net Core.", analysisContext.CodeSource.Location);
			hasErrors = true;
		}

		return hasErrors
			? RunResult.RunTimeError
			: runResult;
	}

	private async Task<RunResult> LoadAndAnalyzeCodeSourceAsync(AppAnalysisContext analysisContext, CancellationToken cancellationToken)
	{
		Log.Information("Start analyzing the code source \"{CodeSourcePath}\".", analysisContext.CodeSource.Location);

		using var workspace = MSBuildWorkspace.Create();

		workspace.RegisterWorkspaceFailedHandler(OnCodeSourceLoadError);

		Log.Information("Start loading the code source \"{CodeSourcePath}\".", analysisContext.CodeSource.Location);
		var solution = await analysisContext.CodeSource.LoadSolutionAsync(workspace, cancellationToken)
														.ConfigureAwait(false);
		if (solution == null)
		{
			Log.Error("Failed to load solution from the code source \"{CodeSourcePath}\".", analysisContext.CodeSource.Location);
			return RunResult.RunTimeError;
		}

		LogSolutionLoadResult(analysisContext, workspace, solution);

		Log.Information("Load banned API data and initialize analyzers");
		var solutionCompatibilityAnalyzer = SolutionCompatibilityAnalyzer.CreateAnalyzer(cancellationToken);
		Log.Information("Start validating the solution.");

		RunResult validationResult = await solutionCompatibilityAnalyzer.AnalyzeSolution(solution, analysisContext, cancellationToken);
			
		Log.Information("Successfully finished validating the solution.");
		return validationResult;
	}

	private void LogSolutionLoadResult(AppAnalysisContext analysisContext, MSBuildWorkspace workspace, Solution solution)
	{
		int loadFailuresCount = workspace.Diagnostics.Count(diagnostic => diagnostic.Kind == WorkspaceDiagnosticKind.Failure);

		if (loadFailuresCount == 0)
		{
			Log.Information("Successfully loaded the code source \"{CodeSourcePath}\".", analysisContext.CodeSource.Location);
		}
		else
		{
			Log.Warning("The code source \"{CodeSourcePath}\" was loaded with {FailuresCount} error(s). Some projects may not have been loaded correctly, " +
						"so the report may be incomplete.", 
						analysisContext.CodeSource.Location, loadFailuresCount);
		}

		Log.Information("Count of loaded projects: {ProjectsCount}.", solution.ProjectIds.Count);
	}

	private void OnCodeSourceLoadError(WorkspaceDiagnosticEventArgs e)
	{
		switch (e.Diagnostic.Kind)
		{
			case WorkspaceDiagnosticKind.Failure:
				Log.Error("{WorkspaceDiagnostic}", e.Diagnostic);
				break;
			case WorkspaceDiagnosticKind.Warning:
				Log.Warning("{WorkspaceDiagnostic}", e.Diagnostic);
				break;
		}
	}
}