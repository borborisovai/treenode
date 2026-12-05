namespace treenode;

public class BinaryTree<T> where T : IComparable<T>
{
    public Node<T>? Root { get; private set; }

    public BinaryTree(Node<T>? root = null)
    {
        Root = root;
    }

    public void Insert(T value)
    {
        Root = InsertNode(Root, value);
        if (Root is not null) Root.Parent = null;
    }

    private Node<T> InsertNode(Node<T>? node, T value)
    {
        if (node is null) return new Node<T>(value);

        int cmp = value.CompareTo(node.Value);
        if (cmp < 0)
            node.LeftBranch = InsertNode(node.LeftBranch, value);
        else if (cmp > 0)
            node.RightBranch = InsertNode(node.RightBranch, value);
        else
            return node;

        return DoBalance(node);
    }

    public Node<T>? Find(T value)
    {
        Node<T>? current = Root;
        while (current is not null)
        {
            int cmp = value.CompareTo(current.Value);
            if (cmp == 0) return current;
            current = cmp < 0 ? current.LeftBranch : current.RightBranch;
        }
        return null;
    }

    public void Delete(T value)
    {
        Root = DeleteNode(Root, value);
        if (Root is not null) Root.Parent = null;
    }

    private Node<T>? DeleteNode(Node<T>? node, T value)
    {
        if (node is null) return null;

        int cmp = value.CompareTo(node.Value);
        if (cmp < 0)
        {
            node.LeftBranch = DeleteNode(node.LeftBranch, value);
        }
        else if (cmp > 0)
        {
            node.RightBranch = DeleteNode(node.RightBranch, value);
        }
        else
        {
            if (node.LeftBranch is null) return node.RightBranch;
            if (node.RightBranch is null) return node.LeftBranch;

            Node<T> minRight = GetMin(node.RightBranch);
            node.Value = minRight.Value;
            node.RightBranch = DeleteNode(node.RightBranch, minRight.Value);
        }

        return DoBalance(node);
    }

    private static Node<T> GetMin(Node<T> node)
    {
        while (node.LeftBranch is not null)
            node = node.LeftBranch;
        return node;
    }

    private static void FixNode(Node<T> node)
    {
        if (node.LeftBranch is not null) node.LeftBranch.Parent = node;
        if (node.RightBranch is not null) node.RightBranch.Parent = node;
        node.Height = Math.Max(node.LeftBranch?.GetHeight() ?? 0, node.RightBranch?.GetHeight() ?? 0) + 1;
    }

    public static Node<T> RotateLeft(Node<T> x)
    {
        Node<T> y = x.RightBranch!;
        Node<T>? temp = y.LeftBranch;

        y.LeftBranch = x;
        x.RightBranch = temp;

        FixNode(x);
        FixNode(y);
        return y;
    }

    public static Node<T> RotateRight(Node<T> y)
    {
        Node<T> x = y.LeftBranch!;
        Node<T>? temp = x.RightBranch;

        x.RightBranch = y;
        y.LeftBranch = temp;

        FixNode(y);
        FixNode(x);
        return x;
    }

    public static Node<T> DoBalance(Node<T> node)
    {
        FixNode(node);
        int balance = node.GetBalance();

        if (balance > 1)
        {
            if (node.LeftBranch!.GetBalance() < 0)
                node.LeftBranch = RotateLeft(node.LeftBranch);
            return RotateRight(node);
        }

        if (balance < -1)
        {
            if (node.RightBranch!.GetBalance() > 0)
                node.RightBranch = RotateRight(node.RightBranch);
            return RotateLeft(node);
        }

        return node;
    }

    public List<T> PreorderTraversal()
    {
        List<T> result = new();
        Preorder(Root, result);
        return result;
    }

    private static void Preorder(Node<T>? node, List<T> result)
    {
        if (node is null) return;
        result.Add(node.Value);
        Preorder(node.LeftBranch, result);
        Preorder(node.RightBranch, result);
    }

    public List<T> InorderTraversal()
    {
        List<T> result = new();
        Inorder(Root, result);
        return result;
    }

    private static void Inorder(Node<T>? node, List<T> result)
    {
        if (node is null) return;
        Inorder(node.LeftBranch, result);
        result.Add(node.Value);
        Inorder(node.RightBranch, result);
    }

    public List<T> PostorderTraversal()
    {
        List<T> result = new();
        Postorder(Root, result);
        return result;
    }

    private static void Postorder(Node<T>? node, List<T> result)
    {
        if (node is null) return;
        Postorder(node.LeftBranch, result);
        Postorder(node.RightBranch, result);
        result.Add(node.Value);
    }

    public void ShowTree()
    {
        if (Root is null)
            Console.WriteLine("Дерево пустое");
        else
            Root.ShowTree();
    }
}

