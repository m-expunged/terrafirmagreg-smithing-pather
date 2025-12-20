class Program
{
    static void Main()
    {
        int[] possibleSteps = { -15, -6, -9, -3, 2, 7, 13, 16 };

        while (true)
        {
            Console.Write("Enter target (or 'q' to quit): ");
            string targetInput = Console.ReadLine();
            if (targetInput?.Trim().ToLower() == "q")
                break;

            if (!int.TryParse(targetInput, out int finishedTarget))
            {
                Console.WriteLine("Invalid target. Resetting...\n");
                continue;
            }

            // Read finishers safely
            int finisher1 = ReadIntOrReset("Enter first finisher: ");
            if (finisher1 == int.MinValue) continue;

            int finisher2 = ReadIntOrReset("Enter second finisher: ");
            if (finisher2 == int.MinValue) continue;

            int finisher3 = ReadIntOrReset("Enter third finisher: ");
            if (finisher3 == int.MinValue) continue;

            int[] finishers = { finisher1, finisher2, finisher3 };
            int target = finishedTarget - finishers.Sum();

            var path = FindShortestPath(0, target, possibleSteps);

            Console.WriteLine($"\nFinished Target: {finishedTarget}");
            Console.WriteLine($"Finishers (must be last moves): {string.Join(" ", finishers)}");
            Console.WriteLine($"Adjusted Target: {target}");

            if (path != null)
            {
                var fullPath = path.Concat(finishers).ToList();
                Console.WriteLine($"Shortest Path (with finishers at end): {string.Join(" ", fullPath)}\n");
            }
            else
            {
                Console.WriteLine("No path found.\n");
            }

            Console.WriteLine("---- Resetting ----\n");
        }
    }

    // Helper: safely read an integer or reset
    static int ReadIntOrReset(string message)
    {
        Console.Write(message);
        string input = Console.ReadLine();

        if (!int.TryParse(input, out int value))
        {
            Console.WriteLine("Invalid number. Resetting...\n");
            return int.MinValue; // special signal to reset
        }

        return value;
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