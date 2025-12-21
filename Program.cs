class Program
{
    static void Main()
    {
        int[] possibleSteps = { -15, -6, -9, -3, 2, 7, 13, 16 };

        while (true)
        {
            if (!TryReadInt("Enter target: ", out int finishedTarget)) continue;
            if (!TryReadInt("Enter first finisher: ", out int finisher1)) continue;
            if (!TryReadInt("Enter second finisher: ", out int finisher2)) continue;
            if (!TryReadInt("Enter third finisher: ", out int finisher3)) continue;

            int[] finishers = { finisher1, finisher2, finisher3 };
            int target = finishedTarget - finishers.Sum();
            var path = FindShortestPath(0, target, possibleSteps);

            Console.WriteLine($"\nAdjusted Target: {target}");
            Console.WriteLine($"Finishers (must be last moves): {string.Join(" ", finishers)}\n");

            Console.Write($"Shortest Path (with finishers at end): ");

            if (path != null)
            {
                path = [.. path.OrderByDescending(x => x)];

                for (int i = 0; i < path.Count; i++)
                {
                    Console.ForegroundColor = path[i] > 0 ? ConsoleColor.Green : ConsoleColor.Red;
                    Console.Write($"{path[i]} ");
                }

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"{string.Join(" ", finishers)}\n");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine("No path found.\n");
            }

            Console.WriteLine("---- Resetting ----\n");
        }
    }

    static bool TryReadInt(string message, out int value)
    {
        Console.Write(message);
        var input = Console.ReadLine();

        if (!int.TryParse(input, out value))
        {
            Console.WriteLine($"Invalid number: {input} \n");
            Console.WriteLine("---- Resetting ----\n");
            return false;
        }

        return true;
    }

    static List<int> FindShortestPath(int start, int target, int[] steps)
    {
        var queue = new Queue<(int pos, List<int> path)>();
        var visited = new HashSet<int>();

        queue.Enqueue((start, new List<int>()));
        visited.Add(start);

        while (queue.Count > 0)
        {
            var (pos, path) = queue.Dequeue();

            if (pos == target)
                return path;

            foreach (var step in steps)
            {
                int next = pos + step;

                if (!visited.Contains(next))
                {
                    visited.Add(next);
                    var newPath = new List<int>(path) { step };
                    queue.Enqueue((next, newPath));
                }
            }
        }

        return null;
    }
}