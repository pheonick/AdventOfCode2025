namespace AdventOfCode2025
{
    internal static class Day06
    {
        public static void Solve()
        {
            var inputLines = File.ReadAllLines("./Day06.txt");

            var solution1 = 0L;
            var solution2 = 0L;

            var sol1InputLines = inputLines.Select(line => line.Split(' ', StringSplitOptions.RemoveEmptyEntries)).ToArray();
            for (var i = 0; i < sol1InputLines[0].Length; i++)
            {
                var numbers = new List<long>();
                var op = sol1InputLines[^1][i];

                for (var j = 0; j < sol1InputLines.Length - 1; j++)
                {
                    numbers.Add(long.Parse(sol1InputLines[j][i]));
                }

                solution1 += op switch
                {
                    "*" => numbers.Aggregate((x, y) => x * y),
                    "+" => numbers.Sum(),
                    _ => throw new NotImplementedException()
                };
            }

            var sol2InputLines = inputLines.Select(line => line.ToArray()).ToArray();
            var sol2Numbers = new List<long>();
            for (var i = sol2InputLines[0].Length - 1; i >= 0; i--)
            {
                var number = new List<char>();
                for (var j = 0; j < sol2InputLines.Length - 1; j++)
                {
                    number.Add(sol2InputLines[j][i]);
                }

                var conc = string.Concat(number);
                if (long.TryParse(conc, out var result))
                {
                    sol2Numbers.Add(result);

                    var op = sol2InputLines[^1][i];
                    if (op != ' ')
                    {
                        solution2 += op switch
                        {
                            '*' => sol2Numbers.Aggregate((x, y) => x * y),
                            '+' => sol2Numbers.Sum(),
                            _ => throw new NotImplementedException()
                        };

                        sol2Numbers.Clear();
                    }
                }
            }

            //var lineSplitIndices = new List<long>();
            //for (var i = 0; i < inputLines[^1].Length; i++)
            //{
            //    if (inputLines[^1][i] != ' ')
            //    {
            //        lineSplitIndices.Add(i);
            //    }
            //}

            //var sol2InputLines = new List<List<string>>();
            //foreach (var inputLine in inputLines)
            //{
            //    var split = new List<string>();
            //    foreach (var lineSplitIndex in lineSplitIndices.Reverse<long>())
            //    {
            //        split.Add(inputLine[lineSplitIndex..]);
            //    }
            //}

            //for (var i = 0; i < inputLines[0].Length; i++)
            //{
            //    var numbers = new List<long>();
            //    var op = inputLines[^1][i];

            //    for (var j = 0; j < inputLines.Length - 1; j++)
            //    {
            //        numbers.Add(long.Parse(inputLines[j][i]));
            //    }

            //    solution2 += op switch
            //    {
            //        "*" => numbers.Aggregate((x, y) => x * y),
            //        "+" => numbers.Sum(),
            //        _ => throw new NotImplementedException()
            //    };
            //}

            Console.WriteLine($"Solution1: {solution1}");
            Console.WriteLine($"Solution2: {solution2}");
        }
    }
}
