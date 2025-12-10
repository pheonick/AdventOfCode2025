namespace AdventOfCode2025
{
    internal static class Day09
    {
        public static void Solve()
        {
            var inputLines = File.ReadAllLines("./Day09.txt");

            var points = inputLines.Select(static l =>
            {
                var split = l.Split(',').Select(long.Parse).ToArray();
                return (x: split[0], y: split[1]);
            }).ToArray();

            var lines = new List<((long x, long y), (long x, long y))>();

            for (var i = 1; i < points.Length; i++)
            {
                lines.Add((points[i - 1], points[i]));
            }
            lines.Add((points[^1], points[0]));

            var maxSize = 0L;
            var maxSize2 = 0L;

            for (var i = 0; i < points.Length; i++)
            {
                var pi = points[i];

                for (var j = i + 1; j < points.Length; j++)
                {
                    var pj = points[j];

                    var size = (Math.Abs(pi.x - pj.x) + 1) * (Math.Abs(pi.y - pj.y) + 1);

                    maxSize = Math.Max(maxSize, size);

                    if (size > maxSize2)
                    {
                        var minX = Math.Min(pi.x, pj.x);
                        var maxX = Math.Max(pi.x, pj.x);
                        var minY = Math.Min(pi.y, pj.y);
                        var maxY = Math.Max(pi.y, pj.y);

                        if (lines.All(l =>
                        {
                            var lMinX = Math.Min(l.Item1.x, l.Item2.x);
                            var lMaxX = Math.Max(l.Item1.x, l.Item2.x);
                            var lMinY = Math.Min(l.Item1.y, l.Item2.y);
                            var lMaxY = Math.Max(l.Item1.y, l.Item2.y);

                            if (maxX > lMinX && lMaxX > minX && maxY > lMinY && lMaxY > minY)
                            {
                                return false;
                            }

                            return true;
                        }))
                        {
                            maxSize2 = size;
                        }
                    }
                }
            }

            var solution1 = maxSize;
            var solution2 = maxSize2;

            Console.WriteLine($"Solution1: {solution1}");
            Console.WriteLine($"Solution2: {solution2}");
            // 1550582096 too low
            // 1624057680
            // 2140106974 too large
        }
    }
}
