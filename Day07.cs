namespace AdventOfCode2025
{
    internal static class Day07
    {
        public static void Solve()
        {
            var map = File.ReadAllLines("./Day07.txt").Select(line => line.ToArray()).ToArray();

            var width = map[0].Length;
            var height = map.Length;

            var startingPoint = (map[0].IndexOf('S'), 0);

            var points = new Queue<(int x, int y)>();
            points.Enqueue(startingPoint);

            var splitters = new HashSet<(int x, int y)>();

            var paths = new Dictionary<(int x, int y), long>
            {
                { startingPoint, 1 }
            };

            while (points.TryDequeue(out var point))
            {
                if (map.CharAtOrDefault(point.y + 1, point.x) == '^')
                {
                    if (!splitters.Contains((point.x, point.y + 1)))
                    {
                        points.Enqueue((point.x - 1, point.y + 1));
                        points.Enqueue((point.x + 1, point.y + 1));
                        splitters.Add((point.x, point.y + 1));

                        var temp = paths[point];
                        paths[point] = 0;
                        paths.TryAdd((point.x - 1, point.y + 1), 0);
                        paths[(point.x - 1, point.y + 1)] += temp;
                        paths.TryAdd((point.x + 1, point.y + 1), 0);
                        paths[(point.x + 1, point.y + 1)] += temp;
                    }
                }
                else
                {
                    if (point.y + 1 <= height)
                    {
                        points.Enqueue((point.x, point.y + 1));

                        var temp = paths[point];
                        paths[point] = 0;
                        paths.TryAdd((point.x, point.y + 1), 0);
                        paths[(point.x, point.y + 1)] += temp;
                    }
                }
            }

            var solution1 = splitters.Count;
            var solution2 = paths.Sum(x => x.Value);

            Console.WriteLine($"Solution1: {solution1}");
            Console.WriteLine($"Solution2: {solution2}");
        }
    }
}
