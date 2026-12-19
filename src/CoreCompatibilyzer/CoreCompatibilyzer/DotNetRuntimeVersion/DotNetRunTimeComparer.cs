using System.Collections.Generic;

namespace CoreCompatibilyzer.DotNetRuntimeVersion;

public class DotNetRunTimeComparer : IComparer<DotNetRuntime>
{
	public static readonly DotNetRunTimeComparer Instance = new DotNetRunTimeComparer();

	public int Compare(DotNetRuntime x, DotNetRuntime y)
	{
		bool oneIsNetStandard20_Or_21 = (x is DotNetRuntime.DotNetStandard20 or DotNetRuntime.DotNetStandard21) || 
										(y is DotNetRuntime.DotNetStandard20 or DotNetRuntime.DotNetStandard21);
		bool oneIsNetCore20_Or_21 = (x is DotNetRuntime.DotNetCore20 or DotNetRuntime.DotNetCore21 or DotNetRuntime.DotNetCore22) ||
									(y is DotNetRuntime.DotNetCore20 or DotNetRuntime.DotNetCore21 or DotNetRuntime.DotNetCore22);
		
		if (oneIsNetCore20_Or_21 && oneIsNetStandard20_Or_21)
			return 0;

		return TrivialCompare(x, y);
	}

	private int TrivialCompare(DotNetRuntime x, DotNetRuntime y)
	{
		if (x > y)
			return 1;
		else if (x < y)
			return -1;
		else
			return 0;
	}
}
