namespace AdventOfCode2025
{
    internal static class Day11
    {
        public static void Solve()
        {
            var paths = File.ReadAllLines("./Day11.txt").Select(l =>
            {
                var split = l.Split();

                var label = split[0][..^1];

                var paths = new HashSet<string>(split[1..]);

                return (label, paths);
            }).ToDictionary(k => k.label, v => v.paths);

            var solution1 = Solve(paths, "you", "out");
            var solution2 = 0L;

            Console.WriteLine($"Solution1: {solution1}");
            Console.WriteLine($"Solution2: {solution2}");
        }

        private static long Solve(Dictionary<string, HashSet<string>> paths, string from, string to)
        {
            var result = 0L;

            var startingPaths = paths[from];

            var queue = new Queue<(string Label, HashSet<string> Visited)>();
            foreach (var startingPath in startingPaths)
            {
                queue.Enqueue((startingPath, new HashSet<string>([from])));
            }

            while (queue.TryDequeue(out var path))
            {
                if (path.Label == to)
                {
                    result++;
                    continue;
                }

                foreach (var nextPath in paths[path.Label])
                {
                    if (path.Visited.Contains(nextPath))
                    {
                        continue;
                    }

                    queue.Enqueue((nextPath, [.. path.Visited, nextPath]));
                }
            }

            return result;
        }
    }
}
