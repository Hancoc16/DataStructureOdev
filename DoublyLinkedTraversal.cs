public static void TraverseForward<T>(DNode<T>? head)
{
    for (var cur = head; cur != null; cur = cur.Next)
        Console.WriteLine(cur.Data);
}
