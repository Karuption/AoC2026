using System.Collections;

namespace Aoc2026.Day1;

public static class Solution
{
	public const string InputFile = "Day1/Input.txt";

	public static int[] InputData
		=> File.ReadLines(InputFile)
			   .Select(int.Parse)
			   .ToArray();

	public static int FirstStar(int[] inputs)
		=> PreProcessInput(inputs)
		   .OrderByDescending(x => x.Value)
		   .Take(3)
		   .Select(pair => pair.Key)
		   .Aggregate(1, (a, b) => a * b);

	public static int FirstStarFunc(int[] inputs)
		=> inputs.GroupBy(
					 x => x,
					 (k, val) => (key: k, count: val.Count())
				 )
				 .OrderByDescending(x => x.count)
				 .Take(3)
				 .Select(pair => pair.key)
				 .Aggregate(1, (a, b) => a * b);

	public static int SecondStar(int[] inputs)
		=> PreProcessInput(inputs)
		   .OrderBy(x => x.Value)
		   .Take(3)
		   .Select(pair => pair.Key)
		   .Aggregate(1, (a, b) => a * b);

	public static int SecondStarFunc(int[] inputs)
		=> inputs.GroupBy(
					 x => x,
					 (k, val) => (key: k, count: val.Count())
				 )
				 .OrderBy(x => x.count)
				 .Take(3)
				 .Select(pair => pair.key)
				 .Aggregate(1, (a, b) => a * b);

	private static Dictionary<int, int> PreProcessInput(int[] inputs)
	{
		var dict = inputs.Distinct()
						 .ToDictionary(x => x, _ => 0);

		foreach (var input in inputs)
			dict[input] += 1;
		return dict;
	}
}
