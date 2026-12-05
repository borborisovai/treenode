namespace treenode;

public class Node<T> where T : IComparable<T>
{
    public Node<T>? Parent { get; set; }
    public Node<T>? LeftBranch { get; set; }
    public Node<T>? RightBranch { get; set; }

    public T Value { get; set; }
    public int Height { get; set; } = 1;

    public Node(T value, Node<T>? parent = null)
    {
        Value = value;
        Parent = parent;
    }

    public int GetHeight() => Height;

    public int GetBalance()
    {
        return (LeftBranch?.GetHeight() ?? 0) - (RightBranch?.GetHeight() ?? 0);
    }

    public void ShowTree(int treeHeight = 0)
    {
        for (int i = 0; i < treeHeight; i++) Console.Write("  ");
        Console.WriteLine(Value);

        if (LeftBranch is not null)
            LeftBranch.ShowTree(treeHeight + 1);

        if (RightBranch is not null)
            RightBranch.ShowTree(treeHeight + 1);
    }

    public void ShowCurrentNode()
    {
        Console.WriteLine("====[Node]====");
        Console.WriteLine($"Значение: {Value}");
        Console.WriteLine($"Высота: {Height}, Баланс: {GetBalance()}");
        if (Parent is not null) Console.WriteLine($"Родитель: {Parent.Value}");
        if (LeftBranch is not null) Console.WriteLine($"Левая ветвь: {LeftBranch.Value}");
        if (RightBranch is not null) Console.WriteLine($"Правая ветвь: {RightBranch.Value}");
    }
}
