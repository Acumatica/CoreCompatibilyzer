using System.Collections.Generic;

namespace CoreCompatibilyzer.DotNetRuntimeVersion;

public class DotNetRunTimeComparer : IComparer<DotNetRuntime>
{
	public static readonly DotNetRunTimeComparer Instance = new DotNetRunTimeComparer();

	public int Compare(DotNetRuntime x, DotNetRuntime y)
	{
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
