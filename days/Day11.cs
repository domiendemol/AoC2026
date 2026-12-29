namespace AoC2026;

public class Day11
{
    class Instruction
    {
        public string fullInstrStr;
        public Func<long, long> func;
        public Func<long, long> reverse;
        public Func<long, bool> reverseDoubleCondition;
        public Func<long, bool> impossibleCondition;
        public long Eval(long acc) => func(acc);

        public long[] EvalReverse(long acc)
        {
            Console.WriteLine($" {fullInstrStr}, reverting {acc}, double? {(reverseDoubleCondition != null ? reverseDoubleCondition(acc) : false)}, impossible? {(impossibleCondition != null ? impossibleCondition(acc) : false)}");
            if (impossibleCondition != null ? impossibleCondition(acc) : false) return [];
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
        _instructions.Reverse();
        foreach (var instruction in _instructions)
        {
            location = location.SelectMany(l => instruction.EvalReverse(l)).Distinct().Order().ToArray();
            Console.WriteLine($"{string.Join(", ", location)}");
            // Console.WriteLine($"{location.Length}");
        }

        int part2 = location.Length;

        
        return (part1.ToString(), part2.ToString());
    }

    private void ParseInstructions(List<string> input)
    {
        foreach (var line in input)
        {
            var split = line.Split(" if ");
            var instr = split[0].Substring(6);
            Instruction instruction = new Instruction();
            instruction.fullInstrStr = line;
            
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
            
            // REVERSE FUNCTION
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
                    var add = long.Parse(instr.Replace("acc + ", ""));
                    // checked with pos comp, neg add
                    if (condition.Contains('<')) {
                        var comp = long.Parse(condition.Replace("acc < ", ""));
                        instruction.reverse = (long acc) => ((acc < comp + add) ? reverse(acc) : acc);
                        instruction.reverseDoubleCondition = (long acc) => (comp > 0 && acc < comp + add && acc >= comp);            
                        if (add < 0) instruction.impossibleCondition = (long acc) => (acc < comp && acc - add >= comp);
                    }
                    // checked with pos comp:  acc = acc + 1 if acc > 2380
                    // checked with neg comp:  acc = acc + -8 if acc > 1554
                    else {
                        var comp = long.Parse(condition.Replace("acc > ", ""));
                        instruction.reverse = (long acc) => ((acc - add > comp) ? reverse(acc) : acc);
                        instruction.reverseDoubleCondition = (long acc) => (acc - add > comp && acc <= comp);
                        if (add > 0) instruction.impossibleCondition = (long acc) => (acc > comp && acc - add <= comp);
                    }
                }
                else
                {
                    long subtr = long.Parse(instr.Replace("- acc", ""));
                    // checked with pos comp
                    if (condition.Contains('<')) {
                        var comp = long.Parse(condition.Replace("acc < ", ""));
                        instruction.reverse = (long acc) => ((subtr - acc < comp) ? reverse(acc) : acc);
                        instruction.reverseDoubleCondition = (long acc) => (acc >= comp);       
                        instruction.impossibleCondition = (long acc) => (subtr - acc >= comp && acc < comp);
                    }
                    // checked with pos comp:  acc = 4773 - acc if acc > 2385 
                    else {
                        var comp = long.Parse(condition.Replace("acc > ", ""));
                        instruction.reverse = (long acc) => ((subtr - acc > comp) ? reverse(acc) : acc);
                        instruction.reverseDoubleCondition = (long acc) => (acc <= comp);
                        instruction.impossibleCondition = (long acc) => (subtr - acc <= comp && acc > comp);
                    }
                }
            }
            else 
                instruction.reverse = reverse;
            
            _instructions.Add(instruction);
        }
    }
}