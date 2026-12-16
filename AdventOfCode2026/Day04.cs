namespace AdventOfCode2026;

public class Day04(ITestOutputHelper output)
{
    [Theory]
    [InlineData("./test/day4.txt", 16)]
    [InlineData("./input/day4.txt", 8029)]
    public void Part1(string input, long expected)
    {
        long result = 0;

        string[] lines = File.ReadAllLines(input);

        foreach (string line in lines)
        {
            //only use the letters allready there!
            string alphabet = string.Join(null, line.Where(c => c != '?').Distinct());

            if (string.IsNullOrWhiteSpace(alphabet))
            {
                alphabet = "b";
            }

            //then bruteforce?
            int count = line.Count('?');

            result += walk(line, alphabet);
        }

        int walk(string input, string alphabet)
        {
            if (input.Count('?') == 0)
            {
                return instructions(input);
            }

            string replaceFirst(string input2, char r)
            {
                var ret = input2.ToCharArray();
                ret[input2.IndexOf('?')] = r;

                return new string(ret);
            }

            return alphabet.Min(c => walk(replaceFirst(input, c), alphabet));
        }

        Assert.Equal(expected, result);
    }

    int instructions(string line)
    {
        int i;

        for (i = 1; i < line.Length; i++)
        {
            var part = line[0..i];

            for (int j = i; j < line.Length; j += i)
            {
                if (part.StartsWith(line[j..Math.Min((j + i), line.Length)]))
                {
                    if (j + i >= line.Length)
                        return i;

                    continue;
                }

                break;
            }
        }

        return i;
    }


    [Theory]
    [InlineData("./input/day4.txt", 1605)]
    [InlineData("./test/day4_2.txt", 16)]
    public void Part2(string input, long expected)
    {
        long result = long.MaxValue;

        string[] lines = File.ReadAllLines(input);

        var line = string.Join(null, lines);

        bool trycomparet(string part, string line, out string newpart)
        {
            var newpart1 = part.ToCharArray();

            for (int i = 0; i < line.Length; i++)
            {
                if (newpart1[i] == '?')
                {
                    newpart1[i] = line[i];
                }
                else if (line[i] == '?')
                {
                    //do nothing
                }
                else if (newpart1[i] != line[i])
                {
                    newpart = string.Empty;
                    return false;
                }
            }

            newpart = string.Join(null, newpart1);
            return true;
        }

        List<int> possibles = new List<int>();

        for (int i = 1;  i < line.Length; i++)
        {
            var part = line[..i];

            int j;
            for (j = i; j < line.Length; j += i)
            {

                if (trycomparet(part, line[j..Math.Min((j + i), line.Length)], out string part3))
                {
                    part = part3;
                    continue;
                }

                break;
            }

            if(j >= line.Length)
            {
                int inst = instructions(part.Replace('?', 'r'));

                result = inst < result? inst : result;
            }
        }

        Assert.Equal(expected, result);
    }
}