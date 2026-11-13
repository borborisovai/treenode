using treenode;

Console.WriteLine("Введите число для создания дерева корня дерева");
Console.Write("> ");
TreeNode tree = new TreeNode(int.Parse(Console.ReadLine()));
Console.WriteLine("Дерево созданно\n\nВводите числа для добавления их в дерево. Одна строка - одна ветка.\nShow - показать дерево\nFind - Найти и вывести информацию о конкретной ветке\nDelete - Удалить ветку\nЧтобы закончить введите 'Exit'");
while(true){
    Console.Write("> ");
    string s = Console.ReadLine();
    switch (s){
        case "Delete":
            Console.Write("Введите число которе хотите удалить из дерева: ");
            tree.Delete(int.Parse(Console.ReadLine()));
            break;
        case "Show":
            tree.ShowTree();
            break;
        case "Find":
            Console.Write("Введите число которе хотите найти в дереве: ");
            TreeNode? node = tree.Find(int.Parse(Console.ReadLine()));
            node.ShowCurrentNode();
            break;
        case "Exit":
            break;
        default:
            tree.Insert(int.Parse(s));
            break;
    }
    if (s == "Exit") break;

}

tree.ShowTree();
