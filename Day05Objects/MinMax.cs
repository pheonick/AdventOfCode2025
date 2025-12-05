namespace AdventOfCode2025.Day05Objects
{
    internal class MinMax(long min, long max)
    {
        public long Min { get; set; } = min;
        public long Max { get; set; } = max;

        public override string ToString()
        {
            return $"({Min}, {Max})";
        }
    }
}
