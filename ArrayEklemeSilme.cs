public static int Insert(int[] arr, int n, int pos, int x)
{
    if (n >= arr.Length) throw new Exception("no capacity");
    if (pos < 0 || pos > n) throw new Exception("bad pos");

    for (int i = n; i > pos; i--) arr[i] = arr[i - 1];
    arr[pos] = x;
    return n + 1;
}
public static int DeleteAt(int[] arr, int n, int pos)
{
    if (pos < 0 || pos >= n) throw new Exception("bad pos");
    for (int i = pos; i < n - 1; i++) arr[i] = arr[i + 1];
    return n - 1;
}
