public class TNode<T>
{
    public T Data;
    public TNode<T>? Left, Right;
    public TNode(T data) => Data = data;
}

public static TNode<T>? BuildCompleteTree<T>(T[] arr, int i = 0)
{
    if (i >= arr.Length) return null;
    var node = new TNode<T>(arr[i]);
    node.Left = BuildCompleteTree(arr, 2 * i + 1);
    node.Right = BuildCompleteTree(arr, 2 * i + 2);
    return node;
}
