public static void InsertAfter<T>(DNode<T> after, DNode<T> newNode)
{
    newNode.Prev = after;
    newNode.Next = after.Next;
    if (after.Next != null) after.Next.Prev = newNode;
    after.Next = newNode;
}
