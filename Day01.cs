namespace AdventOfCode2025
{
    internal static class Day01
    {
        public static void Solve()
        {
            var inputLines = File.ReadAllLines("./Day01.txt");

            var inputValues = inputLines.Select(static x =>
            {
                var value = int.Parse(x[1..]);
                return x[0] == 'L' ? -value : value;
            });

            var currentValue = 50;

            var solution1 = 0;
            var solution2 = 0;

            foreach (var inputValue in inputValues)
            {
                var fullDivisions = inputValue / 100;
                if (fullDivisions != 0)
                {
                    solution2 += Math.Abs(fullDivisions);
                }

                var newValue = Mod(currentValue + inputValue, 100);

                if (newValue == 0)
                {
                    solution1++;
                    solution2++;
                }
                else if (currentValue != 0 && inputValue > 0 && newValue < currentValue)
                {
                    solution2++;
                }
                else if (currentValue != 0 && inputValue < 0 && newValue > currentValue)
                {
                    solution2++;
                }

                currentValue = newValue;
            }

            Console.WriteLine($"Solution1: {solution1}");
            Console.WriteLine($"Solution2: {solution2}");
        }

        private static int Mod(int value1, int value2)
        {
            return ((value1 % value2) + value2) % value2;
        }
    }
}
