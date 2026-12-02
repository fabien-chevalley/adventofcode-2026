namespace AdventOfCode.Puzzles;

public class Day2Puzzle : Puzzle
{
    private string[] _lines = Array.Empty<string>();

    public override async ValueTask<long> PartOne()
    {
        _lines = await File.ReadAllLinesAsync(Filename);
        var program = _lines[0].ToArray();
        var pattern = "oygbvr";
        long result = 0;

        var path = pattern;
        foreach (var p in program)
        {
            path += pattern;
            
            var position = path.IndexOf(p) + 1;
            path = path.Substring(position);
            result += position;
        }

        return result;
    }
    
    static string SortChars(string s, string order)
    {
        var rank = order.Distinct().Select((c, i) => (c, i)).ToDictionary(x => x.c, x => x.i);
        return string.Concat(s.OrderBy(c => rank.GetValueOrDefault(c, int.MaxValue)));
    }
    
    public override async ValueTask<long> PartTwo()
    {
        _lines = await File.ReadAllLinesAsync(Filename);
        var program = SortChars(_lines[0], "rvbgyo").ToArray();
        var pattern = "oygbvr";
        long result = 0;

        var path = pattern;
        foreach (var p in program)
        {
            path += pattern;
            
            var position = path.IndexOf(p) + 1;
            path = path.Substring(position);
            result += position;
        }

        return result;
    }
}
