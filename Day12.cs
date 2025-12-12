using System.Text.RegularExpressions;

namespace AdventOfCode2025
{
    internal static partial class Day12
    {
        public static void Solve()
        {
            var input = File.ReadAllText("./Day12.txt").Split("\r\n\r\n");

            var shapes = input[..^1].Select(i =>
            {
                var lines = i.Split("\r\n");
                var id = int.Parse(lines[0][..^1]);
                var shape = lines[1..].Select(l => l.Select(p => p == '#' ? 1 : 0).ToArray()).ToArray();
                return (id, shape);
            }).ToDictionary(s => s.id, s => s.shape);

            var regions = input[^1].Split("\r\n").Select(i =>
            {
                var match = RegionRegex().Match(i);

                var width =  int.Parse(match.Groups[1].Value);
                var height = int.Parse(match.Groups[2].Value);

                var shape1 = int.Parse(match.Groups[3].Value);
                var shape2 = int.Parse(match.Groups[4].Value);
                var shape3 = int.Parse(match.Groups[5].Value);
                var shape4 = int.Parse(match.Groups[6].Value);
                var shape5 = int.Parse(match.Groups[7].Value);
                var shape6 = int.Parse(match.Groups[8].Value);

                return new
                {
                    width,
                    height,
                    shape1,
                    shape2,
                    shape3,
                    shape4,
                    shape5,
                    shape6
                };
            }).ToArray();

            var solution = 0L;

            foreach (var region in regions)
            {
                var area = region.width * region.height;

                var neededArea = region.shape1 * shapes[0].Sum(l => l.Sum()) +
                                 region.shape2 * shapes[1].Sum(l => l.Sum()) +
                                 region.shape3 * shapes[2].Sum(l => l.Sum()) +
                                 region.shape4 * shapes[3].Sum(l => l.Sum()) +
                                 region.shape5 * shapes[4].Sum(l => l.Sum()) +
                                 region.shape6 * shapes[5].Sum(l => l.Sum());

                if (neededArea < area)
                {
                    solution++;
                }
            }

            Console.WriteLine($"Solution: {solution}");
        }

        [GeneratedRegex(@"(\d+)x(\d+): (\d+) (\d+) (\d+) (\d+) (\d+) (\d+)")]
        private static partial Regex RegionRegex();
    }
}
