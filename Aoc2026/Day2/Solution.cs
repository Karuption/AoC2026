namespace Aoc2026.Day2;

public enum Position
{
	r = 0,
	o,
	y,
	g,
	b,
	v,
}

public static class Solution
{
	public const string InputFile = "Day2/Input.txt";

	public static char[] InputData
		=> File.ReadAllText(InputFile)
			   .ToCharArray();

	
	public static int FirstStar(char[] inputs, Position startingPosition = Position.r)
	{
		var parsedInput = inputs.Select(x => (int)Enum.Parse<Position>([x]));
			
		var distance = 0;
		var currentPosition = (int) startingPosition;
		foreach (var input in parsedInput)
		{
			var dist = CalculateDistance(currentPosition, input);
			currentPosition = (dist + currentPosition) % 6;
			distance += dist;
		}
		
		return distance;
	}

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
			valCount[(int) Enum.Parse<Position>([input])]++;

		var dist = 0;
		var current = 0;
		foreach (var index in (int[])[0, 5, 4, 3, 2, 1])
		{
			while (valCount[index] > 0)
			{
				dist+= CalculateDistance(current, index);
				current = index;
				valCount[index]--;
			}
		}

		return dist;
	}
}
