namespace Aoc2026.Day2;

public static class Solution
{
	public const string InputFile = "Day2/Input.txt";

	public static char[] InputData
		=> File.ReadAllText(InputFile)
			   .ToCharArray();

	public static int FirstStar(char[] inputs)
	{
		var distance = 0;
		var currentPosition = 0;
		foreach (var input in inputs.Select(ParsePosition))
		{
			var dist = CalculateDistance(currentPosition, input);
			currentPosition = (dist + currentPosition) % 6;
			distance += dist;
		}

		return distance;
	}

	public static int FirstStarFunc(char[] inputs)
		=> inputs.Select(ParsePosition)
				 .Aggregate(
					 (current: 0, total: 0),
					 (cur, newPos) => (newPos, cur.total + CalculateDistance(cur.current, newPos)),
					 x => x.total
				 );

	public static int CalculateDistance(char old, char @new)
		=> CalculateDistance(ParsePosition(old), ParsePosition(@new));
	public static int CalculateDistance(int old, int @new)
	{
		var diff = @new - old;
		var dist = diff % 6 <= 0 ? diff + 6 : diff;
		return dist;
	}

	public static int SecondStar(char[] inputs)
	{
		int[] valCount = new int[6];
		foreach (var input in inputs)
			valCount[ParsePosition(input)]++;

		var dist = 0;
		var current = 0;
		foreach (var index in (int[])[0, 5, 4, 3, 2, 1])
		{
			while (valCount[index] > 0)
			{
				dist += CalculateDistance(current, index);
				current = index;
				valCount[index]--;
			}
		}

		return dist;
	}

	private static readonly Dictionary<char, int> _positionMapping = new()
	{
		['r'] = 0,
		['o'] = 1,
		['y'] = 2,
		['g'] = 3,
		['b'] = 4,
		['v'] = 5,
	};

	private static int ParsePosition(char position)
		=> _positionMapping[position];
}
