using System;
using System.Collections.Generic;

namespace GCUSchedulingNPComplete
{
    class Program
    {
        // === 1. Put your conflict matrix here ===
        //
        // conflictMatrix[i,j] = 1 if lecture i and j share a student, else 0.
        // This must be a symmetric matrix with zeros on the diagonal.
        //
        // Example 5x5 dummy matrix – REPLACE with the one from your assignment:
        //   L0 L1 L2 L3 L4
        // L0 0  1  0  1  0
        // L1 1  0  1  0  0
        // L2 0  1  0  1  1
        // L3 1  0  1  0  1
        // L4 0  0  1  1  0
        private static readonly int[,] conflictMatrix =
        {
            { 0, 1, 0, 1, 0 },
            { 1, 0, 1, 0, 0 },
            { 0, 1, 0, 1, 1 },
            { 1, 0, 1, 0, 1 },
            { 0, 0, 1, 1, 0 }
        };

        static void Main()
        {
            int n = conflictMatrix.GetLength(0);

            // Build adjacency list for convenience
            bool[,] adj = new bool[n, n];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    adj[i, j] = conflictMatrix[i, j] == 1;
                }
            }

            // === Part 1: Minimum number of separate times (chromatic number) ===
            int chromaticNumber;
            int[] bestColoring;
            FindChromaticNumber(adj, out chromaticNumber, out bestColoring);

            Console.WriteLine("=== Lecture Scheduling via Graph Coloring ===");
            Console.WriteLine($"Number of lectures (vertices): {n}");
            Console.WriteLine($"Minimum number of separate times (chromatic number): {chromaticNumber}");
            Console.WriteLine();

            Console.WriteLine("One optimal assignment (lecture -> time slot):");
            for (int v = 0; v < n; v++)
            {
                Console.WriteLine($"Lecture {v} -> Time {bestColoring[v]}");
            }
            Console.WriteLine();

            // === Part 2A: Simple interpretation – # of conflicting pairs (students) ===
            int numConflictPairs = CountConflictPairs(conflictMatrix);
            Console.WriteLine("=== Conflict Pair Count ===");
            Console.WriteLine($"Number of conflicting lecture pairs (assuming each pair is a different student): {numConflictPairs}");
            Console.WriteLine();

            // === Part 2B: Advanced interpretation – Minimum Vertex Cover (exact brute force) ===
            // This finds the smallest set of lectures that touches every conflict edge.
            List<int> minVertexCover = FindMinimumVertexCover(adj);
            Console.WriteLine("=== Minimum Vertex Cover (Advanced NP-Complete Subproblem) ===");
            Console.WriteLine($"Size of minimum vertex cover (smallest set of lectures that touches all conflicts): {minVertexCover.Count}");
            Console.Write("Lectures in one minimum vertex cover: ");
            Console.WriteLine(string.Join(", ", minVertexCover));

            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }

        // --------------------------------------------------------------------
        // Part 1: Graph coloring (backtracking) to find chromatic number
        // --------------------------------------------------------------------
        private static void FindChromaticNumber(bool[,] adj, out int chromaticNumber, out int[] bestColoring)
        {
            int n = adj.GetLength(0);
            int[] colors = new int[n];

            for (int k = 1; k <= n; k++)
            {
                Array.Clear(colors, 0, n);
                if (ColorGraphBacktracking(0, k, adj, colors))
                {
                    chromaticNumber = k;
                    bestColoring = (int[])colors.Clone();
                    return;
                }
            }

            // Fallback (should never happen because n colors always works)
            chromaticNumber = n;
            bestColoring = colors;
        }

        private static bool ColorGraphBacktracking(int v, int maxColors, bool[,] adj, int[] colors)
        {
            int n = adj.GetLength(0);

            if (v == n)
            {
                // All vertices colored
                return true;
            }

            for (int c = 1; c <= maxColors; c++)
            {
                if (IsSafeToColor(v, c, adj, colors))
                {
                    colors[v] = c;

                    if (ColorGraphBacktracking(v + 1, maxColors, adj, colors))
                        return true;

                    colors[v] = 0; // backtrack
                }
            }

            return false;
        }

        private static bool IsSafeToColor(int v, int color, bool[,] adj, int[] colors)
        {
            int n = adj.GetLength(0);
            for (int u = 0; u < n; u++)
            {
                if (adj[v, u] && colors[u] == color)
                {
                    return false;
                }
            }
            return true;
        }

        // --------------------------------------------------------------------
        // Part 2A: Count conflict pairs (simple interpretation of "students")
        // --------------------------------------------------------------------
        private static int CountConflictPairs(int[,] matrix)
        {
            int n = matrix.GetLength(0);
            int count = 0;

            for (int i = 0; i < n; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    if (matrix[i, j] == 1)
                    {
                        count++;
                    }
                }
            }

            return count;
        }

        // --------------------------------------------------------------------
        // Part 2B: Minimum Vertex Cover (exact, exponential-time brute force)
        // --------------------------------------------------------------------
        private static List<int> FindMinimumVertexCover(bool[,] adj)
        {
            int n = adj.GetLength(0);
            int bestSize = n + 1;
            List<int> bestSet = new List<int>();

            int totalSubsets = 1 << n; // 2^n

            for (int mask = 0; mask < totalSubsets; mask++)
            {
                int setSize = CountBits(mask);
                if (setSize >= bestSize) continue; // we already have a smaller solution

                if (IsVertexCover(mask, adj))
                {
                    bestSize = setSize;
                    bestSet = MaskToVertices(mask, n);
                }
            }

            return bestSet;
        }

        private static int CountBits(int mask)
        {
            int count = 0;
            while (mask > 0)
            {
                count += mask & 1;
                mask >>= 1;
            }
            return count;
        }

        private static bool IsVertexCover(int mask, bool[,] adj)
        {
            int n = adj.GetLength(0);

            for (int i = 0; i < n; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    if (!adj[i, j]) continue;

                    bool iIn = ((mask >> i) & 1) == 1;
                    bool jIn = ((mask >> j) & 1) == 1;

                    // Every edge must have at least one endpoint in the set
                    if (!iIn && !jIn)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        private static List<int> MaskToVertices(int mask, int n)
        {
            List<int> vertices = new List<int>();
            for (int i = 0; i < n; i++)
            {
                if (((mask >> i) & 1) == 1)
                    vertices.Add(i);
            }
            return vertices;
        }
    }
}
