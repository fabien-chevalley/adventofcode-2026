namespace AdventOfCode.Puzzles;

public class Day1Puzzle : Puzzle
{
    public override async ValueTask<long> PartOne()
    {
        long count = 1;
        long value = 50;
        var lines = await File.ReadAllLinesAsync(Filename);
        var numbers = lines.Select(int.Parse).ToArray();
        var groups = numbers
            .GroupBy(x => x)
            .Select(g => new { g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Take(3);
        
        return groups.Aggregate(count, (current, group) => current * group.Key);
    }

    public override async ValueTask<long> PartTwo()
    {
        long count = 1;
        long value = 50;
        var lines = await File.ReadAllLinesAsync(Filename);
        var numbers = lines.Select(int.Parse).ToArray();
        var groups = numbers
            .GroupBy(x => x)
            .Select(g => new { g.Key, Count = g.Count() })
            .OrderBy(x => x.Count)
            .Take(3);

        return groups.Aggregate(count, (current, group) => current * group.Key);
    }
}
