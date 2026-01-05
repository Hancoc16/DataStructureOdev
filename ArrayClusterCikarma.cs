public static List<List<int>> ConnectedComponents(int[][] g)
{
    int n = g.Length;
    var vis = new bool[n];
    var comps = new List<List<int>>();

    for (int s = 0; s < n; s++)
    {
        if (vis[s]) continue;

        var comp = new List<int>();
        var q = new Queue<int>();
        q.Enqueue(s);
        vis[s] = true;

        while (q.Count > 0)
        {
            int u = q.Dequeue();
            comp.Add(u);
            foreach (var v in g[u])
                if (!vis[v]) { vis[v] = true; q.Enqueue(v); }
        }

        comps.Add(comp);
    }
    return comps;
}
