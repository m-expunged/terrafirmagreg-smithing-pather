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

            int finishedTarget = int.Parse(targetInput);

            Console.Write("Enter first finisher: ");
            int finisher1 = int.Parse(Console.ReadLine());
            Console.Write("Enter second finisher: ");
            int finisher2 = int.Parse(Console.ReadLine());
            Console.Write("Enter third finisher: ");
            int finisher3 = int.Parse(Console.ReadLine());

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