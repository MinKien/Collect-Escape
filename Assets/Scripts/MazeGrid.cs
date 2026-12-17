using System.Collections.Generic;
using UnityEngine;

// Data of a grid maze (filled in by the level builder) + path finding for the ghosts.
public class MazeGrid : MonoBehaviour
{
    public int size = 10;
    public float cellSize = 4f;
    public Vector3 origin;        // world corner of cell (0,0)
    public bool[] openEast;       // passage (x,z) <-> (x+1,z)
    public bool[] openNorth;      // passage (x,z) <-> (x,z+1)

    static readonly Vector2Int[] Dirs =
    {
        new Vector2Int(1, 0), new Vector2Int(-1, 0), new Vector2Int(0, 1), new Vector2Int(0, -1)
    };

    public Vector3 CellCenter(Vector2Int c)
    {
        return new Vector3(origin.x + (c.x + 0.5f) * cellSize, 0.05f, origin.z + (c.y + 0.5f) * cellSize);
    }

    public Vector2Int WorldToCell(Vector3 p)
    {
        int x = Mathf.Clamp(Mathf.FloorToInt((p.x - origin.x) / cellSize), 0, size - 1);
        int z = Mathf.Clamp(Mathf.FloorToInt((p.z - origin.z) / cellSize), 0, size - 1);
        return new Vector2Int(x, z);
    }

    public Vector2Int RandomCell()
    {
        return new Vector2Int(Random.Range(0, size), Random.Range(0, size));
    }

    // dir: 0 = east, 1 = west, 2 = north, 3 = south
    public bool CanMove(Vector2Int c, int dir)
    {
        switch (dir)
        {
            case 0: return c.x < size - 1 && openEast[c.y * size + c.x];
            case 1: return c.x > 0 && openEast[c.y * size + c.x - 1];
            case 2: return c.y < size - 1 && openNorth[c.y * size + c.x];
            default: return c.y > 0 && openNorth[(c.y - 1) * size + c.x];
        }
    }

    // Breadth-first search. 'path' gets the cells after 'from' up to and including 'to'.
    public bool FindPath(Vector2Int from, Vector2Int to, List<Vector2Int> path)
    {
        path.Clear();
        if (from == to) return true;

        int n = size * size;
        int[] prev = new int[n];
        for (int i = 0; i < n; i++) prev[i] = -2;

        int start = from.y * size + from.x;
        int goal = to.y * size + to.x;
        Queue<int> queue = new Queue<int>();
        prev[start] = -1;
        queue.Enqueue(start);

        while (queue.Count > 0)
        {
            int cur = queue.Dequeue();
            if (cur == goal) break;
            Vector2Int c = new Vector2Int(cur % size, cur / size);
            for (int d = 0; d < 4; d++)
            {
                if (!CanMove(c, d)) continue;
                Vector2Int nb = c + Dirs[d];
                int ni = nb.y * size + nb.x;
                if (prev[ni] != -2) continue;
                prev[ni] = cur;
                queue.Enqueue(ni);
            }
        }

        if (prev[goal] == -2) return false;
        for (int at = goal; at != start; at = prev[at])
            path.Add(new Vector2Int(at % size, at / size));
        path.Reverse();
        return true;
    }
}
