namespace AdventOfCode2025
{
    internal static class Day03
    {
        public static void Solve()
        {
            var inputLines = File.ReadAllLines("./Day03.txt");

            var solution1 = 0L;
            var solution2 = 0L;

            foreach (var line in inputLines)
            {
                solution1 += Solve(2, line);
                solution2 += Solve(12, line);
            }

            Console.WriteLine($"Solution1: {solution1}");
            Console.WriteLine($"Solution2: {solution2}");
        }

        private static long Solve(int length, string line)
        {
            var values = new long[length];
            var remaining = length;
            var lastPos = -1;

            while (remaining > 0)
            {
                for (var i = lastPos + 1; i < line.Length - remaining + 1; i++)
                {
                    var c = int.Parse(line[i].ToString());

                    if (c > values[^remaining])
                    {
                        values[^remaining] = c;
                        lastPos = i;
                    }
                }

                remaining--;
            }

            return values.Aggregate((x, y) => x * 10 + y);
        }
    }
}
