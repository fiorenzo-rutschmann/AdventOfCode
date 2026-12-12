using Xunit.Abstractions;

namespace AdventOfCode2026;

public class Day02(ITestOutputHelper output)
{
    [Theory]
    [InlineData("./test/day2.txt", 16)]
    [InlineData("./test/day2_11.txt", 11)]
    [InlineData("./test/day2_30.txt", 30)]
    [InlineData("./test/day2_35.txt", 35)]
    [InlineData("./input/day2.txt", 3397)]
    public void Part1(string input, long expected)
    {
        long result = 0;

        string feild = "roygbv";

        string program = File.ReadAllText(input);

        int[] programInts = [0, ..program.Select(c => feild.IndexOf(c))];

        for (int i = 0; i < programInts.Length - 1; i++)
        {
            //int value = (programInts[i] + programInts[i + 1]) % 6;
            int value = programInts[i+1] - programInts[i];

            if (value < 0)
                value += 6;

            if (value == 0)
            {
                result += 6;
            }
            else
            {
                result += value;
            }

        }

        Assert.Equal(expected, result);
    }


    [Theory]
    [InlineData("./test/day2_33.txt", 33)]
    [InlineData("./input/day2.txt", 5515)]
    public void Part2(string input, long expected)
    {
        long result = 0;

        string feild = "roygbv";

        string program = File.ReadAllText(input);

        int[] programInts = [0, .. program.Select(c => feild.IndexOf(c))];


        var zeros = programInts.Where(a => a == 0);

        programInts = [..zeros, .. programInts.Where(a => a != 0).OrderDescending()];


        for (int i = 0; i < programInts.Length - 1; i++)
        {
            //int value = (programInts[i] + programInts[i + 1]) % 6;
            int value = programInts[i + 1] - programInts[i];

            if (value < 0)
                value += 6;

            if (value == 0)
            {
                result += 6;
            }
            else
            {
                result += value;
            }

        }

        Assert.Equal(expected, result);
    }
}