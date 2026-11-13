namespace treenode;

public class TreeNode
{
    TreeNode? Parent {get; set;}
    TreeNode? LeftBranch {get; set;}
    TreeNode? RightBranch {get; set;}

    int Value {get; set;} = 0;

    public TreeNode? Insert(int value) {
        if(value < Value){
            if (LeftBranch is null) LeftBranch = new TreeNode(value, this);
            LeftBranch.Insert(value);
            return LeftBranch;
        }
        else if(value > Value){
            if (RightBranch is null) RightBranch = new TreeNode(value, this);
            RightBranch.Insert(value);
            return RightBranch;
        }
        return null;
    }

    public TreeNode? Find(int value){
        if(value == Value) return this;
        if(value < Value && LeftBranch is not null) return LeftBranch.Find(value);
        if(value > Value && RightBranch is not null) return RightBranch.Find(value);
        return null;
    }

    public TreeNode? Delete(int value){
        TreeNode? node = this.Find(value);
        if (node is null) return null;

        if (LeftBranch is not null){
            Value = LeftBranch.Value;
            if (LeftBranch.RightBranch is not null) RightBranch = LeftBranch.RightBranch;
            if (LeftBranch.LeftBranch is not null) LeftBranch = LeftBranch.LeftBranch;
        }
        else if (RightBranch is not null){
            Value = RightBranch.Value;
            if (RightBranch.RightBranch is not null) RightBranch = RightBranch.RightBranch;
            if (RightBranch.LeftBranch is not null) LeftBranch = RightBranch.LeftBranch;
        }
        else if (Parent is not null){
            if (node.Value < node.Parent?.Value) node.Parent.LeftBranch = null;
            else if (node.Value > node.Parent?.Value) node.Parent.RightBranch = null;
        }
        else throw new Exception("Невозможно удалить ветку в вакуме");
        return node;
    }

    public TreeNode(int value, TreeNode? parent = null) {
        Value = value;
        if (parent is not null) Parent = parent;
    }

    public int GetHeight(){
        return Math.Max(LeftBranch?.Value ?? 0, RightBranch?.Value ?? 0) + 1;
    }

    public int GetBalance(){
        return (LeftBranch?.GetHeight() ?? 0) - (RightBranch?.GetHeight() ?? 0);
    }

    public void DoBalance(){
        throw new NotImplementedException();
    }

    public void ShowTree(int TreeHeight = 0){
        for(int i = 0; i < TreeHeight; i++) Console.Write("");
        Console.WriteLine(Value);

        if (LeftBranch is not null) {
            LeftBranch.ShowTree(TreeHeight + 1);
        }

        if (RightBranch is not null) {
            RightBranch.ShowTree(TreeHeight + 1);
        }
    }

    public void ShowCurrentNode(){
        Console.WriteLine($"====[Node]====");
        Console.WriteLine($"Значение: {Value}");
        if (Parent is not null) Console.WriteLine($"Родитель: {Parent.Value}");
        if (LeftBranch is not null) Console.WriteLine($"Левая ветвь: {LeftBranch.Value}");
        if (RightBranch is not null) Console.WriteLine($"Правая ветвь: {RightBranch.Value}");
    }

    public static void RotateLeft(TreeNode node){
        TreeNode? oldParent, oldLeftBranch;
        oldParent = node.Parent;
        oldLeftBranch = node.LeftBranch;


        node.LeftBranch?.RightBranch = node;
        node.Parent = node.LeftBranch;
        node.LeftBranch = null;
    }

    public static void RotateRight(TreeNode node){
        TreeNode? oldParent, oldRightBranch;
        oldParent = node.Parent;
        oldRightBranch = node.RightBranch;

        node.LeftBranch = node.Parent;
        node.Parent = node.Parent?.Parent;

        // node.LeftBranch = null;

    }

}

