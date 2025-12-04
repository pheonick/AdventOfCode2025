namespace AdventOfCode2025
{
    internal static class Day02
    {
        public static void Solve()
        {
            var input = File.ReadAllText("./Day02.txt");

            var ranges = input.Split(',').Select(x => x.Split('-')).Select(x => (long.Parse(x.First()), long.Parse(x.Last())));

            var solution1 = 0L;
            var solution2 = 0L;

            foreach (var (start, end) in ranges)
            {
                for (var item = start; item <= end; item++)
                {
                    solution1 += Solve1(item);
                    solution2 += Solve2(item);
                }
            }

            Console.WriteLine($"Solution1: {solution1}");
            Console.WriteLine($"Solution2: {solution2}");
        }

        private static long Solve1(long item)
        {
            var itemString = item.ToString();

            if (itemString.Length % 2 != 0)
            {
                return 0;
            }

            var firstHalf = itemString[..(itemString.Length / 2)];
            var secondHalf = itemString[(itemString.Length / 2)..];
            if (firstHalf.SequenceEqual(secondHalf))
            {
                return item;
            }

            return 0;
        }

        private static long Solve2(long item)
        {
            var itemString = item.ToString();

            var divisibles = new List<int>();

            for (var i = 1; i <= itemString.Length / 2; i++)
            {
                if (itemString.Length % i == 0)
                {
                    divisibles.Add(i);
                }
            }

            foreach (var divisible in divisibles)
            {
                var parts = new List<string>();

                for (var i = 0; i < itemString.Length; i += divisible)
                {
                    var startIndex = i;
                    var endIndex = i + divisible;

                    var part = itemString[startIndex..endIndex];
                    parts.Add(part);
                }

                var firstPart = parts[0];

                var allEqual = parts.All(x => x.SequenceEqual(firstPart));
                if (allEqual)
                {
                    return item;
                }
            }

            return 0;
        }
    }
}
