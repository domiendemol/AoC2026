using System.Text.RegularExpressions;

namespace AoC2026;

public class Day5
{
    enum Operation
    {
        REPLACE,
        DIVIDE,
        OCTAL,
        ADD,
        MULTIPLY,
        BACKSPACE
    }

    List<Button> _buttons = [];
    
    public (string, string) Run(List<string> lines)
    {
        // parse input to buttons
        MatchCollection matches = Regex.Matches(lines[0], @"\[([^\]]+)\]");
        foreach (Match match in matches)
        {
            Button button;
            string buttonStr = match.Groups[1].Value;
            if (buttonStr.Contains("->"))
                button = new Button(){op = Operation.REPLACE, param1 = Convert.ToInt32(buttonStr.Split("->")[0]), param2 = Convert.ToInt32(buttonStr.Split("->")[1])};
            else if (buttonStr.Contains("/"))
                button = new Button(){op = Operation.DIVIDE, param1 = Convert.ToInt32(buttonStr[1..])};
            else if (buttonStr.Contains("oct"))
                button = new Button(){op = Operation.OCTAL};
            else if (buttonStr.Contains("*"))
                button = new Button(){op = Operation.MULTIPLY, param1 = Convert.ToInt32(buttonStr[1..])};
            else if (buttonStr.Contains("bksp"))
                button = new Button(){op = Operation.BACKSPACE};
            else
                button = new Button(){op = Operation.ADD, param1 = Convert.ToInt32(buttonStr)};
            _buttons.Add(button);
        }

        // part 1: depth 3
        HashSet<int> numbers = new HashSet<int>();
        FindAllNumbers(numbers, 3, 0, 0);
        int part1 = numbers.Sum();
        
        // part 2: until infinity and beyond
        numbers = new HashSet<int>();
        FindAllNumbers(numbers, Int32.MaxValue, 0, 0);
        int part2 = numbers.Sum();

        return (part1.ToString(), part2.ToString());
    }

    void FindAllNumbers(HashSet<int> numbers, int maxButtonPresses, int value, int index)
    {
        if (index >= maxButtonPresses) return;

        // mash all buttons
        foreach (Button button in _buttons)
        {
            int newValue = button.Exec(value);
            if (newValue >= 10000) continue;

            if (numbers.Add(newValue) || index < 2)
                FindAllNumbers(numbers, maxButtonPresses, newValue, index + 1);
        }
    }
    
    
    
    struct Button
    {
        public Operation op;
        public int param1;
        public int param2;
        
        public int Exec(int value)
        {
            switch (op)
            {
                case Operation.REPLACE:
                    return ReplaceDigit(value, param1, param2);
                case Operation.DIVIDE:
                    return value / param1;
                case Operation.OCTAL:
                    return DecToOctal(value);
                case Operation.ADD:
                    return value * 10 + param1;
                case Operation.MULTIPLY:
                    return value * param1;
                case Operation.BACKSPACE:
                    return value / 10;
            }

            return 0;
        }
    }
    
    // attempts to optimize by avoid string operations
    // didn't really make much difference
    static int[] octalNum = new int[5];
    static int DecToOctal(int n)
    {
        int result = 0;
        
        octalNum = new int[5];
        int i = 0;
        while (n != 0)
        {
            octalNum[i] = n % 8;
            n /= 8;
            i++;
        }

        for (int j = i - 1; j >= 0; j--)
            result += octalNum[j] * ((int) Math.Pow(10, j));
        return result;
    }
    
    static int ReplaceDigit(int number, int oldDigit, int newDigit)
    {
        if (number == 0)
            return oldDigit == 0 ? newDigit : 0;

        int result = 0;
        int place = 1;

        while (number > 0)
        {
            int digit = number % 10;
            if (digit == oldDigit)
                digit = newDigit;

            result += digit * place;
            place *= 10;
            number /= 10;
        }

        return result;
    }
}