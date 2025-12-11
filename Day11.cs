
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

            var solution2 = Solve2(paths, "svr", "dac") *
                            Solve2(paths, "dac", "fft") *
                            Solve2(paths, "fft", "out")
                            +
                            Solve2(paths, "svr", "fft") *
                            Solve2(paths, "fft", "dac") *
                            Solve2(paths, "dac", "out");

            Console.WriteLine($"Solution1: {solution1}");
            Console.WriteLine($"Solution2: {solution2}");
        }

        private static long Solve(Dictionary<string, HashSet<string>> paths, string from, string to)
        {
            var result = 0L;

            var startingPaths = paths[from];

            var queue = new Queue<string>();
            foreach (var startingPath in startingPaths)
            {
                queue.Enqueue(startingPath);
            }

            while (queue.TryDequeue(out var path))
            {
                if (path == to)
                {
                    result++;
                    continue;
                }

                foreach (var nextPath in paths[path])
                {
                    queue.Enqueue(nextPath);
                }
            }

            return result;
        }

        private static long Solve2(Dictionary<string, HashSet<string>> paths, string from, string to)
        {
            var counts = new Dictionary<string, int>
            {
                { from, 1 }
            };

            var inputs = new Dictionary<string, int>();

            foreach (var path in paths)
            {
                foreach (var node in path.Value)
                {
                    inputs.TryAdd(node, 0);
                    inputs[node]++;
                }
            }
            var queue = new Queue<string>();
            foreach (var path in paths)
            {
                inputs.TryGetValue(path.Key, out var input);
                if (input == 0)
                {
                    queue.Enqueue(path.Key);
                }
            }
            var order = new List<string>();

            while (queue.TryDequeue(out var item))
            {
                order.Add(item);

                if (paths.TryGetValue(item, out var nodes))
                {
                    foreach (var node in nodes)
                    {
                        inputs[node]--;
                        if (inputs[node] == 0)
                        {
                            queue.Enqueue(node);
                        }
                    }
                }
            }

            foreach (var item in order)
            {
                if (paths.TryGetValue(item, out var nodes))
                {
                    foreach (var node in nodes)
                    {
                        counts.TryAdd(node, 0);
                        counts.TryAdd(item, 0);
                        counts[node] += counts[item];
                    }
                }
            }

            counts.TryGetValue(to, out var count);
            return count;
        }
    }
}
