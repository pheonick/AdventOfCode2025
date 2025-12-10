namespace AdventOfCode2025
{
    internal static class Day10
    {
        public static void Solve()
        {
            var inputLines = File.ReadAllLines("./Day10.txt").Select(l =>
            {
                var split = l.Split(' ');
                return (
                    indicators: split[0].Trim(['[', ']']).Select(i => i == '#').ToArray(),
                    wirings: split[1..^1].Select(w => w.Trim(['(', ')']).Split(',').Select(int.Parse).ToArray()).ToArray(),
                    requirements: split[^1].Trim(['{', '}']).Split(',').Select(int.Parse).ToArray()
                );
            });

            var solution1 = 0L;

            foreach (var (indicators, wirings, _) in inputLines)
            {
                var queue = new Queue<(bool[] Indicators, int ButtonsCount, int LastButton)>();
                queue.Enqueue((new bool[indicators.Length], 0, 0));

                while (queue.TryDequeue(out var attempt))
                {
                    if (attempt.Indicators.SequenceEqual(indicators))
                    {
                        solution1 += attempt.ButtonsCount;
                        break;
                    }

                    for (var i = attempt.LastButton; i < wirings.Length; i++)
                    {
                        var wiring = wirings[i];

                        bool[] newAttemptIndicators = [.. attempt.Indicators];
                        foreach (var wire in wiring)
                        {
                            newAttemptIndicators[wire] = !newAttemptIndicators[wire];
                        }

                        var newAttemptButtonsCount = attempt.ButtonsCount + 1;
                        var newAttemptLastButton = i;

                        queue.Enqueue((newAttemptIndicators, newAttemptButtonsCount, newAttemptLastButton));
                    }
                }
            }

            Console.WriteLine($"Solution1: {solution1}");
        }
    }
}
