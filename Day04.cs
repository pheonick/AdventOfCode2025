namespace AdventOfCode2025
{
    internal static class Day04
    {
        public static void Solve()
        {
            var map = File.ReadAllLines("./Day04.txt").Select(l => l.ToArray()).ToArray();

            var replacables = FindReplacables(map);

            var solution1 = replacables.Count;
            var solution2 = solution1;

            while (replacables.Count > 0)
            {
                foreach (var (y, x) in replacables)
                {
                    map[y][x] = '.';
                }
                replacables = FindReplacables(map);
                solution2 += replacables.Count;
            }

            Console.WriteLine($"Solution1: {solution1}");
            Console.WriteLine($"Solution2: {solution2}");
        }

        private static List<(int y, int x)> FindReplacables(char[][] map)
        {
            var replacables = new List<(int y, int x)>();

            for (var y = 0; y < map.Length; y++)
            {
                for (var x = 0; x < map[y].Length; x++)
                {
                    var c = map[y][x];
                    if (c == '@')
                    {
                        if (CountAround(map, x, y) < 4)
                        {
                            replacables.Add((y, x));
                        }
                    }
                }
            }

            return replacables;
        }

        private static int CountAround(char[][] map, int x, int y)
        {
            var count = 0;

            var pointsToCheck = new[]
            {
                (y - 1, x    ),
                (y - 1, x - 1),
                (y - 1, x + 1),
                (y    , x - 1),
                (y    , x + 1),
                (y + 1, x    ),
                (y + 1, x - 1),
                (y + 1, x + 1)
            };

            foreach (var (ny, nx) in pointsToCheck)
            {
                if (map.CharAtOrDefault(ny, nx) == '@')
                {
                    count++;
                }
            }

            return count;
        }
    }
}
