using Aoc2026.Day2;

namespace Aoc2026.Test.Unit.Day2;

public class SolutionTests
{
	private char[] _given = "roygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbv".ToCharArray();
	
	[Test]
	[Arguments(Position.r, Position.o, 1)]
	[Arguments(Position.o, Position.b, 3)]
	[Arguments(Position.b, Position.b, 6)]
	[Arguments(Position.b, Position.v, 1)]
	[Arguments(Position.v, Position.b, 5)]
	public async Task FirstStarCalculateDistance(int old, int @new, int expected)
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
	[Arguments(193050)]
	public async Task SecondSolutionExample(int expected)
	{
		var sut = Aoc2026.Day2.Solution.SecondStar(_given);
		
		await Assert.That(sut).IsEqualTo(expected);
	}

	[Test]
	public async Task SecondStarSolution()
	{
		var sut = Aoc2026.Day2.Solution.SecondStar(Aoc2026.Day2.Solution.InputData);
		await Assert.That(sut).IsEqualTo(284762202);
	} 
}
