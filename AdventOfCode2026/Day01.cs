using Xunit.Abstractions;

namespace AdventOfCode2026;

public class Day01(ITestOutputHelper output)
{
    [Theory]
    [InlineData("./test/day1.txt", 186276)]
    [InlineData("./input/day1.txt", 122120325)]
    public void Part1(string input, long expected)
    {
        long result = 1;

        string[] lines = File.ReadAllLines(input);
        var longs = lines.Select(a => long.Parse(a)).ToArray();

        var nunber_times = new Dictionary<long, long>();

        foreach (long i in longs)
        {
            if (nunber_times.ContainsKey(i))
            {
                nunber_times[i] += 1;
            }
            else
            {
                nunber_times[i] = 1;
            }
        }


        var top3 = nunber_times.OrderByDescending(a => a.Value).Take(3).ToList();
        top3.ForEach(a => result *= a.Key);


        Assert.Equal(expected, result);
    }


    [Theory]
    [InlineData("./test/day1.txt", 193050)]
    [InlineData("./input/day1.txt", 134809948)]
    public void Part2(string input, long expected)
    {
        long result = 1;

        string[] lines = File.ReadAllLines(input);
        var longs = lines.Select(a => long.Parse(a)).ToArray();

        var nunber_times = new Dictionary<long, long>();

        foreach (long i in longs)
        {
            if (nunber_times.ContainsKey(i))
            {
                nunber_times[i] += 1;
            }
            else
            {
                nunber_times[i] = 1;
            }
        }


        var top3 = nunber_times.OrderBy(a => a.Value).Take(3).ToList();
        top3.ForEach(a => result *= a.Key);


        Assert.Equal(expected, result);
    }
}