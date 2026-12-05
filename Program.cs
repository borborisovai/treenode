using treenode;

BinaryTree<int> tree = new();

Console.WriteLine("Введите число для создания корня дерева:");
Console.Write("> ");
tree.Insert(int.Parse(Console.ReadLine()!));

Console.WriteLine("Дерево создано\n\nВводите числа для добавления их в дерево (одна строка — одно число).\nShow - показать дерево\nOrders - показать прямой, поперечный и обратный обходы\nFind - найти и вывести информацию о ветке\nDelete - удалить ветку\nЧтобы закончить введите 'Exit'");

while (true)
{
    Console.Write("> ");
    string? s = Console.ReadLine();
    if (s is null || s == "Exit") break;

    switch (s)
    {
        case "Delete":
            Console.Write("Введите число которое хотите удалить из дерева: ");
            tree.Delete(int.Parse(Console.ReadLine()!));
            break;
        case "Show":
            tree.ShowTree();
            break;
        case "Orders":
            Console.WriteLine("Preorder:  " + string.Join(", ", tree.PreorderTraversal()));
            Console.WriteLine("Inorder:   " + string.Join(", ", tree.InorderTraversal()));
            Console.WriteLine("Postorder: " + string.Join(", ", tree.PostorderTraversal()));
            break;
        case "Find":
            Console.Write("Введите число которое хотите найти в дереве: ");
            Node<int>? node = tree.Find(int.Parse(Console.ReadLine()!));
            if (node is not null)
                node.ShowCurrentNode();
        else
            Console.WriteLine("Такого числа в дереве нет");
        break;
        default:
            if (int.TryParse(s, out int val))
                tree.Insert(val);
        else
            Console.WriteLine("Неизвестная команда");
        break;
    }
}

tree.ShowTree();
