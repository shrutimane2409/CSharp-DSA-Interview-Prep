namespace Algorithms;

/// <summary>Original worked examples for interview study; not a record of completed submissions.</summary>
public static class Practice
{
    // O(n) time / O(k) space, where k is the number of distinct values.
    public static Dictionary<int, int> Frequencies(IEnumerable<int> values)
    {
        var counts = new Dictionary<int, int>();
        foreach (var value in values)
            counts[value] = counts.GetValueOrDefault(value) + 1;
        return counts;
    }

    // O(n) time / O(1) space. Input must already be sorted.
    public static bool HasPairWithSum(int[] sorted, long target)
    {
        int left = 0, right = sorted.Length - 1;
        while (left < right)
        {
            long sum = (long)sorted[left] + sorted[right];
            if (sum == target) return true;
            if (sum < target) left++; else right--;
        }
        return false;
    }

    // O(n) time / O(1) space. Exactly width consecutive values.
    public static long MaxWindowSum(int[] values, int width)
    {
        if (width <= 0 || width > values.Length) throw new ArgumentOutOfRangeException(nameof(width));
        long sum = 0;
        for (int i = 0; i < width; i++) sum += values[i];
        long best = sum;
        for (int i = width; i < values.Length; i++)
        {
            sum += (long)values[i] - values[i - width];
            best = Math.Max(best, sum);
        }
        return best;
    }

    // O(log n) time / O(1) space. First index with value >= target (or Length).
    public static int LowerBound(int[] sorted, int target)
    {
        int left = 0, right = sorted.Length;
        while (left < right)
        {
            int mid = left + (right - left) / 2;
            if (sorted[mid] < target) left = mid + 1; else right = mid;
        }
        return left;
    }

    // O(n) time / O(n) space. Only bracket characters are permitted.
    public static bool BalancedBrackets(string input)
    {
        var pending = new Stack<char>();
        foreach (char c in input)
        {
            if (c is '(' or '[' or '{') pending.Push(c);
            else
            {
                char expected = c switch { ')' => '(', ']' => '[', '}' => '{', _ => '\0' };
                if (expected == '\0' || !pending.TryPop(out char open) || open != expected) return false;
            }
        }
        return pending.Count == 0;
    }

    // O(V+E) time / O(V) space. Unweighted graph; -1 if unreachable.
    public static int ShortestHops(IReadOnlyDictionary<int, int[]> graph, int start, int end)
    {
        var seen = new HashSet<int> { start };
        var queue = new Queue<(int Node, int Distance)>();
        queue.Enqueue((start, 0));
        while (queue.TryDequeue(out var item))
        {
            if (item.Node == end) return item.Distance;
            if (!graph.TryGetValue(item.Node, out var adjacent)) continue;
            foreach (int next in adjacent)
                if (seen.Add(next)) queue.Enqueue((next, item.Distance + 1));
        }
        return -1;
    }

    // O(n) time / O(1) space. Choose nonadjacent positive values (or choose none).
    public static long MaxNonAdjacentSum(int[] values)
    {
        long older = 0, previous = 0;
        foreach (int value in values)
        {
            long current = Math.Max(previous, older + value);
            older = previous;
            previous = current;
        }
        return previous;
    }

    public sealed record Node(int Value, Node? Left = null, Node? Right = null);

    // O(n) time / O(h) call stack. Count nodes along longest root-to-leaf path.
    public static int Height(Node? root) =>
        root is null ? 0 : 1 + Math.Max(Height(root.Left), Height(root.Right));
}
