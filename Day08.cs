using System.Numerics;

namespace AdventOfCode2025
{
    internal static class Day08
    {
        public static void Solve()
        {
            var inputLines = File.ReadAllLines("./Day08.txt");

            var vectors = inputLines.Select(l => new Vector3(l.Split(',').Select(float.Parse).ToArray())).ToArray();

            var distances = new List<(float, Vector3, Vector3)>();

            for (var i = 0; i < vectors.Length; i++)
            {
                for (var j = i + 1; j < vectors.Length; j++)
                {
                    distances.Add((Vector3.Distance(vectors[i], vectors[j]), vectors[i], vectors[j]));
                }
            }

            var sortedDistances = distances.OrderBy(a => a.Item1);

            var thousandCircuits = MakeCircuits(sortedDistances.Take(1000), vectors.Length).circuits;
            var lastVectors = MakeCircuits(sortedDistances, vectors.Length).lastVectors;

            var solution1 = thousandCircuits.Take(3).Select(c => c.Count).Aggregate((x, y) => x * y);
            var solution2 = ((long)lastVectors.Item1.X) * ((long)lastVectors.Item2.X);

            Console.WriteLine($"Solution1: {solution1}");
            Console.WriteLine($"Solution2: {solution2}");
        }

        private static (IEnumerable<HashSet<Vector3>> circuits, (Vector3, Vector3) lastVectors) MakeCircuits(IEnumerable<(float, Vector3, Vector3)> distances, int maxCount)
        {
            var circuits = new List<HashSet<Vector3>>();
            (Vector3, Vector3) lastVectors = default;

            foreach (var distance in distances)
            {
                if (circuits.Any(c => c.Contains(distance.Item2) && c.Contains(distance.Item3)))
                {
                    continue;
                }

                var a = circuits.FirstOrDefault(c => c.Contains(distance.Item2));
                if (a != null)
                {
                    var b = circuits.FirstOrDefault(c => c.Contains(distance.Item3));
                    if (b != null)
                    {
                        circuits.Remove(a);
                        foreach (var v in a)
                        {
                            b.Add(v);
                        }
                    }
                    else
                    {
                        a.Add(distance.Item3);
                    }
                }
                else
                {
                    var b = circuits.FirstOrDefault(c => c.Contains(distance.Item3));
                    if (b != null)
                    {
                        b.Add(distance.Item2);
                    }
                    else
                    {
                        circuits.Add([distance.Item2, distance.Item3]);
                    }
                }

                lastVectors = (distance.Item2, distance.Item3);

                if (circuits.Count == 1 && circuits[0].Count == maxCount)
                {
                    break;
                }
            }

            return (circuits.OrderByDescending(c => c.Count), lastVectors);
        }
    }
}
