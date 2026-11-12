namespace Labs.Lab4;
using System.Collections;

public class Node<T>
{
    private T _value;
    private Node<T>? _next;
    
    public T Value
    {
        get { return _value; }
        set { this._value = value; }
    }
    public Node<T>? Next
    {
        get { return _next; }
        set { this._next = value; }
    }
    
    public Node(T value)
    {
        _value = value;
        _next = null;
    }
}

public class ForwardList<T> : IEnumerable<T>
{
    private Node<T>? _start;
    private Node<T>? _end;

    public ForwardList()
    {
        _start = null;
        _end = null;
    }

    public void Add(T value)
    {
        Node<T> newNode = new Node<T>(value);
        if (_start == null || _end == null)
        {
            _start = _end = newNode;
        }
        else
        {
            _end.Next = newNode;
            _end = newNode;
        }
    }

    public IEnumerator<T> GetEnumerator()
    {
        Node<T>? current = _start;
        while (current != null)
        {
            yield return current.Value;
            current = current.Next;
        }
    }
    
    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
    
    public override string ToString()
    {
        string result = "";
        Node<T>? current = _start;
        while (current != null)
        {
            result += current.Value + 
                      (current.Next != null ? ", " : "");
            current = current.Next;
        }
        return result;
    }
}