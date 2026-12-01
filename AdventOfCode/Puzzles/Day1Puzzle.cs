namespace AdventOfCode.Puzzles;

public class Day1Puzzle : Puzzle
{
    public override async ValueTask<long> PartOne()
    {
        var lines = await File.ReadAllLinesAsync(Filename);

        return lines
            .Select(int.Parse)
            .CountBy(x => x)
            .OrderByDescending(x => x.Value)
            .Take(3)
            .Aggregate(1L, (product, x) => product * x.Key);
    }

    public override async ValueTask<long> PartTwo()
    {
        var lines = await File.ReadAllLinesAsync(Filename);

        return lines
            .Select(int.Parse)
            .CountBy(x => x)
            .OrderBy(x => x.Value)
            .Take(3)
            .Aggregate(1L, (product, x) => product * x.Key);
    }
}
