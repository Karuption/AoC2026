using Aoc2026.Day2;

namespace Aoc2026.Test.Unit.Day2;

public class SolutionTests
{
	private char[] _given = "roygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbv".ToCharArray();
	
	[Test]
	[Arguments('r', 'o', 1)]
	[Arguments('o', 'b', 3)]
	[Arguments('b', 'b', 6)]
	[Arguments('b', 'v', 1)]
	[Arguments('v', 'b', 5)]
	public async Task FirstStarCalculateDistance(char old, char @new, int expected)
		=> await Assert.That(Solution.CalculateDistance(old, @new)).IsEqualTo(expected);
	
	
	[Test]
	[Arguments("o", 1)]
	[Arguments("ob", 4)]
	[Arguments("obb", 10)]
	[Arguments("obbv", 11)]
	[Arguments("obbvb", 16)]
	[Arguments("roygbv", 11)]
	[Arguments("vbgyor", 30)]
	[Arguments("vvvvvv", 35)]
	public async Task FirstSolutionExample(string input, int expected)
	{
		var sut = Aoc2026.Day2.Solution.FirstStar(input.ToCharArray());
		
		await Assert.That(sut).IsEqualTo(expected);
	}

	[Test]
	public async Task FirstStarSolution()
	{
		var sut = Aoc2026.Day2.Solution.FirstStar(Aoc2026.Day2.Solution.InputData);
		await Assert.That(sut).IsEqualTo(3582);
	} 
	[Test]
	public async Task FirstStarSolutionFunctional()
	{
		var sut = Aoc2026.Day2.Solution.FirstStarFunc(Aoc2026.Day2.Solution.InputData);
		await Assert.That(sut).IsEqualTo(3582);
	} 
	
	[Test]
	[Arguments("rybryb", 32)]
	[Arguments("vrvbvg", 33)]
	[Arguments("groovyyoyo", 55)]
	[Arguments("roygbvroygbvroygbv", 103)]
	public async Task SecondSolutionExample(string input, int expected)
	{
		var sut = Aoc2026.Day2.Solution.SecondStar(input.ToCharArray());
		
		await Assert.That(sut).IsEqualTo(expected);
	}

	[Test]
	public async Task SecondStarSolution()
	{
		var sut = Aoc2026.Day2.Solution.SecondStar(Aoc2026.Day2.Solution.InputData);
		await Assert.That(sut).IsEqualTo(5695);
	} 
}
