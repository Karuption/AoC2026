namespace Aoc2026.Test.Unit.Day1;

public class SolutionTests
{
	private int[] _given =
	[
		57,
		57,
		55,
		57,
		76,
		78,
		57,
		45,
		43,
		78,
		43,
		76,
		43,
		78,
		57,
		45,
		57,
		76,
		43,
		43,
		76
	];
	
	[Test]
	[Arguments(186276)]
	public async Task FirstSolutionExample(int expected)
	{
		var sut = Aoc2026.Day1.Solution.FirstStar(_given);
		
		await Assert.That(sut).IsEqualTo(expected);
	}

	[Test]
	public async Task FirstStarSolution()
	{
		var sut = Aoc2026.Day1.Solution.FirstStar(Aoc2026.Day1.Solution.InputData);
		await Assert.That(sut).IsEqualTo(36376469);
	} 
	
	[Test]
	public async Task FirstStarSolutionFunctional()
	{
		var sut = Aoc2026.Day1.Solution.FirstStarFunc(Aoc2026.Day1.Solution.InputData);
		await Assert.That(sut).IsEqualTo(36376469);
	} 
	
	[Test]
	[Arguments(193050)]
	public async Task SecondSolutionExample(int expected)
	{
		var sut = Aoc2026.Day1.Solution.SecondStar(_given);
		
		await Assert.That(sut).IsEqualTo(expected);
	}

	[Test]
	public async Task SecondStarSolution()
	{
		var sut = Aoc2026.Day1.Solution.SecondStar(Aoc2026.Day1.Solution.InputData);
		await Assert.That(sut).IsEqualTo(284762202);
	} 
	[Test]
	public async Task SecondStarSolutionFunctional()
	{
		var sut = Aoc2026.Day1.Solution.SecondStarFunc(Aoc2026.Day1.Solution.InputData);
		await Assert.That(sut).IsEqualTo(284762202);
	} 
}
