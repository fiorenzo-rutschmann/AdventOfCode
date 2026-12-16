using Microsoft.VisualStudio.TestPlatform.CrossPlatEngine.DataCollection;

namespace AdventOfCode2026;

public class Day03(ITestOutputHelper output)
{
    [Theory]
    [InlineData("./test/day3_1.txt", 1)]
    [InlineData("./test/day3_2.txt", 2)]
    [InlineData("./test/day3.txt", 30)]
    [InlineData("./input/day3.txt", 3397)]
    public void Part1(string input, long expected)
    {
        long result = 0;

        string[] lines = File.ReadAllLines(input);

        List<(int x, int y)> done = new List<(int x, int y)>();

        bool get(int y, int x)
        {
            if (y < lines.Length)
            {
                if (x < lines[y].Length)
                {
                    return lines[y][x] == '#';
                }
            }

            return false;
        }

        for (int y = 0; y < lines.Length; y++)
        {
            for (int x = 0; x < lines[y].Length; x++)
            {
                if (lines[y][x] != '#')
                    continue;

                for(int x2 = x+1; x2 < lines[y].Length; x2++)
                {
                    int sidelen = x2 - x;

                    if (
                        get(y, x2) /* top Right */  
                        && get(y+sidelen, x) /* bot left */
                        && get(y + sidelen, x2) /* bot right */
                        )
                    {
                        result++;
                    }
                }
                    
            }
        }

        Assert.Equal(expected, result);
    }


    private int dist((int x, int y) p1, (int x, int y) p2)
    {
        return Math.Abs(p1.x - p2.x) + Math.Abs(p1.y - p2.y);
    }


    [Theory]
    [InlineData("./input/day3.txt", 2467)]
    [InlineData("./test/day3.txt", 50)]
    [InlineData("./test/day3_1.txt", 1)]
    [InlineData("./test/day3_r1.txt", 1)]
    [InlineData("./test/day3_r2.txt", 1)]
    [InlineData("./test/day3_r3.txt", 6)]
    [InlineData("./test/day3_r4.txt", 5)]
    [InlineData("./test/day3_r5.txt", 196)]
    public void Part2(string input, long expected)
    {
        long result = 0;

        string[] lines = File.ReadAllLines(input);

        List<(int x, int y)> points = new List<(int, int)>();

        bool get(int y, int x)
        {
            if (y < lines.Length)
            {
                if (x < lines[y].Length)
                {
                    return lines[y][x] == '#';
                }
            }

            return false;
        }


        for (int y = 0; y < lines.Length; y++)
        {
            for (int x = 0; x < lines[y].Length; x++)
            {
                if(get(y,x))
                    points.Add((x, y));
            }
        }


        for( int i = 0; i < points.Count; i++ ) 
        {
            var p = points[i];

            List<int> distances = new List<int>();

            for (int j = i + 1; j < points.Count; j++)
            {
                var p2 = points[j];
                var targetd = dist(p, p2);

                for (int k = j + 1; k < points.Count; k++)
                {
                    var p3 = points[k];
                    if (dist(p,p3) == targetd && dist(p2, p3) >= targetd)
                    {
                        for (int l = k + 1; l < points.Count; l++)
                        {
                            var p4 = points[l];

                            if (dist(p, p4) >= targetd && dist(p4, p3) == targetd && dist(p4, p2) == targetd && dist(p2, p3) == dist(p, p4))
                            {
                                //output.WriteLine(p.ToString() + " " + p2.ToString() + " " + p3.ToString() + " " + p4.ToString());

                                result++;
                                break;
                            }
                        }
                    }
                }
            }
        }


        Assert.Equal(expected, result);
    }
}