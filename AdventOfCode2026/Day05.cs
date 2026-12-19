using Microsoft.VisualStudio.TestPlatform.Utilities;
using System.Security;
using System.Text.RegularExpressions;
using Xunit.MicrosoftTestingPlatform;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AdventOfCode2026;

public class Day05(ITestOutputHelper output)
{
    [Theory]
    [InlineData("./test/day5.txt", 4278)]
    [InlineData("./input/day5.txt", 17847)]
    public void Part1(string input, ulong expected)
    {
        ulong result = 0;

        string[] lines = File.ReadAllLines(input);

        string instructions = lines[0];

        List<(string name, Func<ulong, ulong, ulong, ulong> op, ulong a, ulong b)> program = new();

        if (instructions.Contains("[bksp]"))
        {
            program.Add(("bkp", bksp, 0, 0));
        }

        if (instructions.Contains("[oct]"))
        {
            program.Add(("oct", oct, 0, 0));
        }

        Regex number = new Regex("\\[(?<a>[0-9])\\]", RegexOptions.Compiled);
        program.AddRange(number.Matches(instructions).Select(m => ("app", append, ulong.Parse(m.Groups["a"].Value), (ulong)0)));

        Regex multi = new Regex("\\[\\*(?<a>[0-9])\\]", RegexOptions.Compiled);
        program.AddRange(multi.Matches(instructions).Select(m => ("mul", multiply, ulong.Parse(m.Groups["a"].Value), (ulong)0)));

        Regex div = new Regex("\\[/(?<a>[0-9])\\]", RegexOptions.Compiled);
        program.AddRange(div.Matches(instructions).Select(m => ("div", divide, ulong.Parse(m.Groups["a"].Value), (ulong)0)));

        Regex rep = new Regex("\\[(?<a>[0-9])->(?<b>[0-9])\\]", RegexOptions.Compiled);
        program.AddRange(rep.Matches(instructions).Select(m => ("rep", replace, ulong.Parse(m.Groups["a"].Value), ulong.Parse(m.Groups["b"].Value))));

        
        
        HashSet<ulong> outputs = new HashSet<ulong>();
        
        
        ulong outp = 0;

        (string, Func<ulong, ulong, ulong, ulong> op, ulong a, ulong b) onep;
        (string, Func<ulong, ulong, ulong, ulong> op, ulong a, ulong b) twop;
        (string, Func<ulong, ulong, ulong, ulong> op, ulong a, ulong b) threep;


        for (int one = 0; one < program.Count; one++)
        {
            outp = 0;

            onep = program[one];

            outp = onep.op(outp, onep.a, onep.b);


            if (outp > 0)
            {
                log(outp, onep);
                outputs.Add(outp);
            }

            for (int two = 0; two < program.Count; two++)
            {
                outp = 0;

                onep = program[one];
                twop = program[two];

                outp = onep.op(outp, onep.a, onep.b);
                outp = twop.op(outp, twop.a, twop.b);

                if (outp > 0)
                {
                    log(outp, onep, twop);
                    outputs.Add(outp);
                }


                for (int three = 0; three < program.Count; three++)
                {
                    outp = 0;

                    onep = program[one];
                    twop = program[two];
                    threep = program[three];

                    outp = onep.op(outp, onep.a, onep.b);
                    outp = twop.op(outp, twop.a, twop.b);
                    outp = threep.op(outp, threep.a, threep.b);

                    if (outp > 0)
                    {
                        log(outp, onep, twop, threep);
                        outputs.Add(outp);
                    }
                }
            }
        }

        result = outputs.Aggregate(0UL, (acc, val) => acc + val);

        Assert.Equal(expected, result);
    }

    void log (ulong outp,  params List<(string Name, Func<ulong, ulong, ulong, ulong> op, ulong a, ulong b)> ops)
    {

        string opsString = string.Join(" ", ops.Select(op => $"{op.Name} A:{op.a} B:{op.b}"));

        string ret = $" {outp:0000}: {opsString}";

        //output.WriteLine(ret);

        //output.WriteLine("1");
    }


    Func<ulong, ulong, ulong, ulong> append = (ulong input, ulong a, ulong b) => input * 10 + a;
    Func<ulong, ulong, ulong, ulong> multiply = (ulong input, ulong a, ulong b) => input * a;
    Func<ulong, ulong, ulong, ulong> divide = (ulong input, ulong a, ulong b) => input / a;

    Func<ulong, ulong, ulong, ulong> replace = (ulong input, ulong a, ulong b) =>
    {
        string inp = input.ToString();

        string rep = a.ToString();
        string with = b.ToString();

        string rets = inp.Replace(rep, with);

        return ulong.Parse(rets);
    };

    Func<ulong, ulong, ulong, ulong> oct = (ulong input, ulong a, ulong b) =>
    {
        ulong mask = 0b111;

        ulong reg = input;

        List<ulong> number = new List<ulong>();

        while (reg != 0)
        {
            number.Add(reg & mask);
            reg = reg >> 3;
        }

        if (!number.Any())
            return 0;

        number.Reverse();
        var rets = string.Join(null, number);

        return ulong.Parse(rets);
    };

    Func<ulong, ulong, ulong, ulong> bksp = (ulong input, ulong a, ulong b) =>
    {
        if (input < 10)
            return 0;

        return Convert.ToUInt64(Math.Round(input / (decimal)10, 0));
    };


    

    [Theory]
    [InlineData("./input/day5.txt", 44938430)]
    [InlineData("./test/day5.txt", 35332647)]
    public void Part2(string input, ulong expected)
    {
        ulong result = ulong.MaxValue;

        string[] lines = File.ReadAllLines(input);

        string instructions = lines[0];

        List<(string name, Func<ulong, ulong, ulong, ulong> op, ulong a, ulong b)> program = new();

        if (instructions.Contains("[bksp]"))
        {
            program.Add(("bkp", bksp, 0, 0));
        }

        if (instructions.Contains("[oct]"))
        {
            program.Add(("oct", oct, 0, 0));
        }

        Regex number = new Regex("\\[(?<a>[0-9])\\]", RegexOptions.Compiled);
        program.AddRange(number.Matches(instructions).Select(m => ("app", append, ulong.Parse(m.Groups["a"].Value), (ulong)0)));

        Regex multi = new Regex("\\[\\*(?<a>[0-9])\\]", RegexOptions.Compiled);
        program.AddRange(multi.Matches(instructions).Select(m => ("mul", multiply, ulong.Parse(m.Groups["a"].Value), (ulong)0)));

        Regex div = new Regex("\\[/(?<a>[0-9])\\]", RegexOptions.Compiled);
        program.AddRange(div.Matches(instructions).Select(m => ("div", divide, ulong.Parse(m.Groups["a"].Value), (ulong)0)));

        Regex rep = new Regex("\\[(?<a>[0-9])->(?<b>[0-9])\\]", RegexOptions.Compiled);
        program.AddRange(rep.Matches(instructions).Select(m => ("rep", replace, ulong.Parse(m.Groups["a"].Value), ulong.Parse(m.Groups["b"].Value))));



        HashSet<ulong> processed = new HashSet<ulong>();

        Queue<ulong> toBeProcessed = new Queue<ulong>();


        toBeProcessed.Enqueue(0);
        //walk each path, path stops when number returns the same or over 4 digits number > 9999
        //Save each output number in the HashSet if its seen dont process it again.

        while (toBeProcessed.TryDequeue(out ulong QueueItem))
        {
            processed.Add(QueueItem);

            foreach (var prog in program)
            {
                ulong value = prog.op(QueueItem, prog.a, prog.b);

                if (value < 10000 && !processed.Contains(value))
                {
                    toBeProcessed.Enqueue(value);
                }
            }
        }

        result = processed.Aggregate(0UL, (acc, val) => acc + val);
        Assert.Equal(expected, result);
    }
}