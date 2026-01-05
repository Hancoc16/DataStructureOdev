public class BinaryHeap<T>
{
    private readonly List<T> a = new();
    private readonly IComparer<T> cmp; // cmp(x,y) < 0 => x daha önde

    public BinaryHeap(IComparer<T> comparer) => cmp = comparer;
    public int Count => a.Count;
    public T Peek() => a[0];

    public void Push(T val)
    {
        a.Add(val);
        SiftUp(a.Count - 1);
    }

    public T Pop()
    {
        if (a.Count == 0) throw new InvalidOperationException("empty heap");
        T root = a[0];
        a[0] = a[^1];
        a.RemoveAt(a.Count - 1);
        if (a.Count > 0) SiftDown(0);
        return root;
    }

    private void SiftUp(int i)
    {
        while (i > 0)
        {
            int p = (i - 1) / 2;
            if (cmp.Compare(a[i], a[p]) < 0) { (a[i], a[p]) = (a[p], a[i]); i = p; }
            else break;
        }
    }

    private void SiftDown(int i)
    {
        int n = a.Count;
        while (true)
        {
            int l = 2 * i + 1, r = 2 * i + 2, best = i;
            if (l < n && cmp.Compare(a[l], a[best]) < 0) best = l;
            if (r < n && cmp.Compare(a[r], a[best]) < 0) best = r;
            if (best == i) break;
            (a[i], a[best]) = (a[best], a[i]);
            i = best;
        }
    }
}

// Kullanım:
var minHeap = new BinaryHeap<int>(Comparer<int>.Default);
var maxHeap = new BinaryHeap<int>(Comparer<int>.Create((x,y) => y.CompareTo(x)));
