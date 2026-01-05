public class DNode<T>
{
    public T Data;
    public DNode<T>? Prev, Next;
    public DNode(T data) => Data = data;
}
