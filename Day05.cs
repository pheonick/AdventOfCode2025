namespace AdventOfCode2025
{
    internal static class Day05
    {
        public static void Solve()
        {
            var inputLines = File.ReadAllText("./Day05.txt");

            var solution1 = 0L;

            var inputSplit = inputLines.Split("\r\n\r\n").ToList();
            var freshIngredientsInputLines = inputSplit[0].Split("\r\n");
            var ingredientsToCheck = inputSplit[1].Split("\r\n").Select(long.Parse);

            var freshIngredientRanges = new List<MinMax>();

            foreach (var freshIngredientsInputLine in freshIngredientsInputLines)
            {
                var freshIngredientsInputLineSplit = freshIngredientsInputLine.Split('-').Select(long.Parse);
                var min = freshIngredientsInputLineSplit.First();
                var max = freshIngredientsInputLineSplit.Last();

                freshIngredientRanges.Add(new MinMax(min, max));
            }

            foreach (var ingredientToCheck in ingredientsToCheck)
            {
                if (freshIngredientRanges.Any(freshIngredient =>
                    (ingredientToCheck >= freshIngredient.Min) &&
                    (ingredientToCheck <= freshIngredient.Max)))
                {
                    solution1++;
                    continue;
                }
            }

            var previousCount = freshIngredientRanges.Count;
            var newCount = 0;

            while (newCount != previousCount)
            {
                var newFreshIngredientRanges = new List<MinMax>();
                previousCount = newCount;

                foreach (var freshIngredientRange in freshIngredientRanges)
                {
                    var newMin = freshIngredientRange.Min;
                    var newMax = freshIngredientRange.Max;

                    // if any both min is lower and max is higher then consume
                    var c = newFreshIngredientRanges.FirstOrDefault(existing =>
                        existing.Min <= newMin && existing.Max >= newMax
                    );
                    if (c != null)
                    {
                        continue;
                    }

                    // if any min already in range then update it's max to new max if max higher
                    var a = newFreshIngredientRanges.FirstOrDefault(existing => existing.Min <= newMin && newMin <= existing.Max && existing.Max <= newMax);
                    if (a != null)
                    {
                        a.Max = newMax;
                    }
                    else
                    {
                        // if any max already in range then update it's min to new min if min lower
                        var b = newFreshIngredientRanges.FirstOrDefault(x => x.Max >= newMax && newMax >= x.Min && x.Min >= newMin);

                        if (b != null)
                        {
                            b.Min = newMin;
                        }
                        else
                        {
                            newFreshIngredientRanges.Add(new MinMax(newMin, newMax));
                        }
                    }
                }

                newCount = newFreshIngredientRanges.Count;
                freshIngredientRanges = newFreshIngredientRanges;
            }

            var solution2 = freshIngredientRanges.Sum(x => x.Max - x.Min + 1);

            Console.WriteLine($"Solution1: {solution1}");
            Console.WriteLine($"Solution2: {solution2}");
        }

        private class MinMax(long min, long max)
        {
            public long Min { get; set; } = min;
            public long Max { get; set; } = max;

            public override string ToString()
            {
                return $"({Min}, {Max})";
            }
        }
    }
}
