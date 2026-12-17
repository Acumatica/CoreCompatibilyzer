using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

using CoreCompatibilyzer.Utils.Common;

namespace CoreCompatibilyzer.Runner.Output.Data
{
	internal class CodeSourceReport
	{
		public string CodeSourceName { get; }

		public int TotalErrorCount { get; }

		public int DistinctApisCount { get; }

		[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
		public IReadOnlyCollection<Line>? DistinctApis { get; }

		public IReadOnlyCollection<ProjectReport> ProjectReports { get; }

		public CodeSourceReport(string codeSourceName, int distinctApisCount, IEnumerable<ProjectReport> projectReports)
		{
			CodeSourceName 	  = codeSourceName.ThrowIfNullOrWhiteSpace();
			DistinctApis 	  = null;
			DistinctApisCount = distinctApisCount;
			ProjectReports 	  = projectReports.ThrowIfNullOrEmpty().ToList();
			TotalErrorCount   = ProjectReports.Sum(report => report.TotalErrorCount);
		}

		public CodeSourceReport(string codeSourceName, IEnumerable<Line>? distinctApis, IEnumerable<ProjectReport> projectReports)
		{
			CodeSourceName 	  = codeSourceName.ThrowIfNullOrWhiteSpace();
			DistinctApis 	  = distinctApis?.ToList();
			DistinctApisCount = DistinctApis?.Count ?? 0;
			ProjectReports 	  = projectReports.ThrowIfNullOrEmpty().ToList();
			TotalErrorCount   = ProjectReports.Sum(report => report.TotalErrorCount);
		}
	}
}
