public class CNode<T>
{
    public T Data;
    public CNode<T>? Next;
    public CNode(T data) => Data = data;
}
public static void Traverse<T>(CNode<T>? tail)
{
    if (tail == null) return;
    var head = tail.Next!;
    var cur = head;
    do
    {
        Console.WriteLine(cur.Data);
        cur = cur.Next!;
    } while (cur != head);
}
public static void InsertAfter<T>(CNode<T> after, CNode<T> newNode)
{
    newNode.Next = after.Next;
    after.Next = newNode;
}
public static void DeleteValue<T>(ref CNode<T>? tail, T value)
{
    if (tail == null) return;

    var prev = tail;
    var cur = tail.Next!; // head

    do
    {
        if (EqualityComparer<T>.Default.Equals(cur.Data, value))
        {
            // tek eleman
            if (cur == prev && cur == tail) { tail = null; return; }

            prev.Next = cur.Next;

            if (cur == tail) tail = prev;     // tail siliniyorsa güncelle
            cur.Next = null;
            return;
        }
        prev = cur;
        cur = cur.Next!;
    } while (cur != tail.Next);
}
