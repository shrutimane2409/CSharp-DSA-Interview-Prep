# C# & SQL interview practice

A learning scaffold with worked examples and tests. The starter reference solutions were prepared with AI assistance; they are not a record of my independently completed interview problems. My personal progress will be added only after I solve and explain each exercise myself.

## Study method

1. Read the goal; hide the reference implementation.
2. Trace the example manually, then implement your own solution.
3. Run tests, add a boundary case and explain the time/space complexity.
4. Record the date and what you learned in [practice log](PRACTICE.md).

| Topic | Exercise | Complexity |
|---|---|---|
| Hashing | Count repeated integers | O(n) time, O(k) space |
| Two pointers | Pair sum in sorted input | O(n), O(1) |
| Sliding window | Maximum fixed-width sum | O(n), O(1) |
| Binary search | First index >= target | O(log n), O(1) |
| Stack | Validate bracket nesting | O(n), O(n) |
| Graph | Fewest hops using BFS | O(V+E), O(V) |
| Dynamic programming | Maximum nonadjacent sum | O(n), O(1) |
| Trees | Height in nodes | O(n), O(h) |

SQL examples cover joins, anti-joins, CTEs and ranking ties. They run in SQLite using synthetic data; PostgreSQL and SQL Server dialect differences are separate practice.

## Run

```bash
dotnet test tests/Algorithms.Tests/Algorithms.Tests.csproj
python3 sql/practice.py
```

No external problem-platform submissions are represented here.
