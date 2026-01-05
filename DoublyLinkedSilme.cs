public static void Delete<T>(ref DNode<T>? head, DNode<T> node)
{
    if (node.Prev != null) node.Prev.Next = node.Next;
    else head = node.Next; // node head ise

    if (node.Next != null) node.Next.Prev = node.Prev;

    node.Prev = node.Next = null;
}
