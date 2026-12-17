using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using CoreCompatibilyzer.Utils.Common;
using CoreCompatibilyzer.Utils.Roslyn.Syntax;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace CoreCompatibilyzer.Utils.Roslyn.Semantic
{
	public static class SematicModelUtils
	{
		/// <summary>
		/// Safely analyse data flow for a <paramref name="node"/> and return <see cref="DataFlowAnalysis"/> if analysis succeeded.
		/// </summary>
		/// <param name="semanticModel">The semanticModel to act on.</param>
		/// <param name="node">The node to analyse.</param>
		/// <returns>
		/// A <see cref="DataFlowAnalysis"/> if the data flow analysis succeeded, <see langword="null"/> if not.
		/// </returns>
		public static DataFlowAnalysis? TryAnalyzeDataFlow(this SemanticModel semanticModel, SyntaxNode node)
		{
			semanticModel.ThrowIfNull();
			node.ThrowIfNull();

			DataFlowAnalysis? dataFlowAnalysis;

			try
			{
				dataFlowAnalysis = semanticModel.AnalyzeDataFlow(node);
			}
			catch (Exception)
			{
				return null;
			}

			return dataFlowAnalysis?.Succeeded == true
				? dataFlowAnalysis
				: null;
		}

		/// <summary>
		/// Get symbol or best candidate symbol from the <see cref="SemanticModel"/>.
		/// </summary>
		/// <param name="semanticModel">The semanticModel to act on.</param>
		/// <param name="node">The node to retrieve symbol for.</param>
		/// <param name="cancellation">Cancellation token.</param>
		/// <returns>
		/// The symbol or the best candidate symbol.
		/// </returns>
		/// <remarks>
		/// The best candidate symbol is determined heuristically based on argument count in case of method group or overloaded method invocation.<br/>
		/// The candidate with the closest match in terms of argument count is selected as the best candidate.
		/// </remarks>
		public static ISymbol? GetSymbolOrBestCandidate(this SemanticModel semanticModel, SyntaxNode node, CancellationToken cancellation)
		{
			node.ThrowOnNull();
			var symbolInfo = semanticModel.CheckIfNull().GetSymbolInfo(node, cancellation);

			// Fast paths
			if (symbolInfo.Symbol != null)
				return symbolInfo.Symbol;
			else if (symbolInfo.CandidateSymbols.Length == 1)
				return symbolInfo.CandidateSymbols[0];
			else if (symbolInfo.CandidateSymbols.IsDefaultOrEmpty ||
					 symbolInfo.CandidateReason is not (CandidateReason.Inaccessible or
														CandidateReason.OverloadResolutionFailure or
														CandidateReason.Ambiguous))
			{
				return null;
			}

			// Try to match symbol with node based on arguments count heuristic
			var argumentList = node.GetArgumentsList();

			if (argumentList == null)
				return symbolInfo.CandidateSymbols.FirstOrDefault();

			return GetBestCandidateHeuristicallyByArgsCount(symbolInfo, argumentList.Arguments.Count);
		}

		[SuppressMessage("Usage", "VSTHRD103:Call async methods when in an async method", Justification = "Aggregated await is used")]
		public static async Task<(SemanticModel? SemanticModel, SyntaxNode? Root)> GetSemanticModelAndRootAsync(this Document document, 
																												CancellationToken cancellation = default)
		{
			document.ThrowIfNull();

			var semanticModelTask = document.GetSemanticModelAsync(cancellation);
			var syntaxRootTask = document.GetSyntaxRootAsync(cancellation);

			await Task.WhenAll(semanticModelTask, syntaxRootTask).ConfigureAwait(false);

			return (semanticModelTask.Result, syntaxRootTask.Result);
		}
	}
}
