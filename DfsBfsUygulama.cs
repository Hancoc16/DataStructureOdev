public static List<int> BFS(int[][] g, int start)
{
    int n = g.Length;
    var vis = new bool[n];
    var order = new List<int>();
    var q = new Queue<int>();

    vis[start] = true;
    q.Enqueue(start);

    while (q.Count > 0)
    {
        int u = q.Dequeue();
        order.Add(u);
        foreach (var v in g[u])
            if (!vis[v]) { vis[v] = true; q.Enqueue(v); }
    }
    return order;
}
