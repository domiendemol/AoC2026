namespace AoC2026;

public class Day11
{
    class Instruction
    {
        public Func<long, long> func;
        public Func<long, long> reverse;
        public Func<long, bool> reverseDoubleCondition;
        public long Eval(long acc) => func(acc);

        public long[] EvalReverse(long acc)
        {
            Console.WriteLine("Reverting " + acc);
            return (reverseDoubleCondition != null && reverseDoubleCondition(acc)) ? new[] { acc, reverse(acc) } : new[] {reverse(acc)};
        }
    }

    private List<Instruction> _instructions = new();
    // private List<Instruction> _reverseInstructions = new();
    
    public (string, string) Run(List<string> input)
    {
        ParseInstructions(input);

        // PART 1
        long part1 = _instructions.Aggregate(2026l, (acc,i ) => i.Eval(acc));
        
        // PART 2
        long[] location = [2026];
        int part2 = 0;
        _instructions.Reverse();
        foreach (var instruction in _instructions)
        {
            location = location.SelectMany(l => instruction.EvalReverse(l)).ToArray();
            Console.WriteLine($"{string.Join(", ", location)}");
        }
        
        /*
        while (location++ < 1000000)
        {
            long itemNr = _instructions.Aggregate(location, (acc,i ) => i.Eval(acc));
            if (itemNr == 2026) part2++;
        }
        */
        
        return (part1.ToString(), part2.ToString());
    }

    private void ParseInstructions(List<string> input)
    {
        foreach (var line in input)
        {
            var split = line.Split(" if ");
            var instr = split[0].Substring(6);
            Instruction instruction = new Instruction();
            Func<long, long> func;
            if (instr.Contains('+'))
                func = (long acc) => acc + long.Parse(instr.Replace("acc + ",""));
            else
                func = (long acc) => long.Parse(instr.Replace(" - acc","")) - acc;

            if (split.Length > 1) {
                var condition = split[1];
                if (condition.Contains('<'))
                    instruction.func = (long acc) => ((acc < long.Parse(condition.Replace("acc < ",""))) ? func(acc) : acc);
                else
                    instruction.func = (long acc) => ((acc > long.Parse(condition.Replace("acc > ",""))) ? func(acc) : acc);
            }
            else 
                instruction.func = func;
            
            // TODO REVERSe FUNCTION
            // With ability to output dual results if there's a condition and input value falls in codition range
            Func<long, long> reverse;
            if (instr.Contains('+'))
                reverse = (long acc) => acc - long.Parse(instr.Replace("acc + ",""));
            else
                reverse = (long acc) => long.Parse(instr.Replace(" - acc","")) - acc;

            if (split.Length > 1) {
                var condition = split[1];
                if (instr.Contains('+'))
                {
                    if (condition.Contains('<')) {
                        var comp = long.Parse(condition.Replace("acc < ", ""));
                        instruction.reverse = (long acc) => ((acc < comp + long.Parse(instr.Replace("acc + ",""))) ? reverse(acc) : acc);
                        instruction.reverseDoubleCondition = (long acc) => (comp > 0 && acc < comp + long.Parse(instr.Replace("acc + ","")) && acc >= comp);                        
                    }
                    else {
                        var comp = long.Parse(condition.Replace("acc > ", ""));
                        instruction.reverse = (long acc) => ((acc < comp + long.Parse(instr.Replace("acc + ",""))) ? reverse(acc) : acc);
                        instruction.reverseDoubleCondition = (long acc) => (comp < 0 && acc < comp + long.Parse(instr.Replace("acc + ","")) && acc >= comp);                        
                    }
                }
                else
                {
                    // TODO
                    if (condition.Contains('<')) {
                        var comp = long.Parse(condition.Replace("acc < ", ""));
                        instruction.reverse = (long acc) => ((acc < comp + long.Parse(instr.Replace("- acc",""))) ? reverse(acc) : acc);
                        instruction.reverseDoubleCondition = (long acc) => (comp > 0 && acc < comp + long.Parse(instr.Replace("- acc","")) && acc >= comp);                        
                    }
                    else {
                        var comp = long.Parse(condition.Replace("acc > ", ""));
                        instruction.reverse = (long acc) => ((acc < comp + long.Parse(instr.Replace("- acc",""))) ? reverse(acc) : acc);
                        instruction.reverseDoubleCondition = (long acc) => (comp < 0 && acc < comp + long.Parse(instr.Replace("- acc","")) && acc >= comp);                        
                    }
                    //instruction.reverse = (long acc) => ((acc > long.Parse(condition.Replace("acc > ",""))) ? reverse(acc) : acc);
                }
            }
            else 
                instruction.reverse = reverse;
            
            _instructions.Add(instruction);
            // _reverseInstructions.Add(instruction);
        }
    }
}