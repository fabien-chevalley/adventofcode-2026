using AdventOfCode.Puzzles;

namespace AdventOfCode.Test;

public class ResolutionTests
{
    [Test]
    [Arguments(typeof(Day1Puzzle), 76923790, 117046800)]
    [Arguments(typeof(Day2Puzzle), 3743, 6241)]
    public async Task Year2026(Type type, long partOneResult, long partTwoResult)
    {
        if (Activator.CreateInstance(type) is not Puzzle puzzle) throw new InvalidOperationException();

        puzzle.Filename = $"../../../../AdventOfCode/Inputs/{type.Name}.input";
        await Assert.That(await puzzle.PartOne()).IsEqualTo(partOneResult);
        await Assert.That(await puzzle.PartTwo()).IsEqualTo(partTwoResult);
    }
}