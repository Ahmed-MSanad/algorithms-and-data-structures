using System;
using System.Runtime.ConstrainedExecution;

public class BinaryTree
{
	private class Node
	{
		public int val { get; set; }
        public Node left { get; set; }
        public Node right { get; set; }
        public Node(int _val)
		{
			val = _val;
        }
        public override string ToString() => $"Node value: {val}.";
    }

    private Node root { get; set; }

    public BinaryTree(int root_value)
    {
        root = new Node(root_value);
    }

    private void _TraverseInorder(Node node)
    {
        if (node is null) return;
        _TraverseInorder(node.left);
        Console.WriteLine(node.val);
        _TraverseInorder(node.right);
    }
    public void PrintInorder()
    {
        this._TraverseInorder(this.root);
    }

    private int _GetMaxVal(Node node)
    {
        if (node is null) return int.MinValue;

        return Math.Max(node.val, Math.Max(_GetMaxVal(node.left), _GetMaxVal(node.right)));
    }
    public int GetMaxVal()
    {
        return this._GetMaxVal(this.root);
    }

    private int _TreeHeight(Node node)
    {
        if(node is null)
        {
            return -1;
        }

        return Math.Max(1 + _TreeHeight(node.left), 1 + _TreeHeight(node.right));
    }
    public int TreeHeight()
    {
        return this._TreeHeight(this.root);
    }


    public void Insert(int val, string direction)
    {
        Node temp = root;
        int srtLen = direction.Length;
        for (int i = 0; i < srtLen - 1; i++)
        {
            if (direction[i] == 'L') temp = temp.left;
            else temp = temp.right;
        }
        if (direction[srtLen - 1] == 'L') temp.left = new Node(val);
        else temp.right = new Node(val);
    }

    private int _CountNodes(Node node)
    {
        if (node is not null)
        {
            return 1 + _CountNodes(node.left) + _CountNodes(node.right);
        }
        return 0;
    }
    public int CountNodes()
    {
        return this._CountNodes(this.root);
    }

    private int _CountLeafNodes(Node node)
    {
        if (node is null) return 0;
        else if (node.left is null && node.right is null) return 1;
        return _CountLeafNodes(node.left) + _CountLeafNodes(node.right);
    }
    public int CountLeafNodes()
    {
        return this._CountLeafNodes(this.root);
    }

    private bool _IsExist(Node node, int valueToSearch)
    {
        if (node is null) return false;
        else if (node.val == valueToSearch) return true;
        return _IsExist(node.left, valueToSearch) || _IsExist(node.right, valueToSearch);
    }
    public bool IsExist(int valueToSearch)
    {
        return this._IsExist(this.root, valueToSearch);
    }

    bool _IsPerfect(Node node)
    {
        int leafCount = CountLeafNodes();
        int nodeCount = CountNodes();
        int treeHeight = TreeHeight();

        return (leafCount * 2 == nodeCount + 1) && (Math.Pow(2, treeHeight + 1) - 1 == nodeCount) && (leafCount == Math.Pow(2, treeHeight));
    }
    public bool IsPerfect()
    {
        return this._IsPerfect(this.root);
    }

    private int _MaxDepth(Node node)
    {
        if (node is null) return 0;

        return Math.Max(1 + _MaxDepth(node.left), 1 + _MaxDepth(node.right));
    }
    public int MaxDepth()
    {
        return this._MaxDepth(this.root);
    }

    private bool IsBalanced(Node root)
    {
        if (root is null) return true;
        return Height(root) != -1;
    }
    private int Height(Node node)
    {
        if (node is null) return 0;

        int left = Height(node.left);
        if (left == -1) return -1;

        int right = Height(node.right);
        if (right == -1 || Math.Abs(left - right) > 1) return -1;

        return 1 + Math.Max(left, right);
    }
    public bool _IsBalanced()
    {
        return this.IsBalanced(this.root);
    }



    public static void Run()
    {
        BinaryTree binaryTree = new(10);

        binaryTree.Insert(20, "L");
        binaryTree.Insert(30, "R");
        binaryTree.Insert(40, "RR");
        binaryTree.Insert(50, "RRL");
        binaryTree.Insert(45, "LL");
        binaryTree.Insert(35, "LR");
        binaryTree.Insert(25, "LLL");
        binaryTree.Insert(15, "LLR");
        binaryTree.Insert(5, "LRR");

        Console.WriteLine($"{new string('*', 20)} Printing Binary Tree in order ${new string('*', 20)}");
        binaryTree.PrintInorder();

        Console.WriteLine($"{new string('*', 20)} Printing Binary Tree Max Value ${new string('*', 20)}");
        Console.WriteLine(binaryTree.GetMaxVal()); // 50

        Console.WriteLine($"{new string('*', 20)} Printing Binary Tree Height ${new string('*', 20)}");
        Console.WriteLine(binaryTree.TreeHeight()); // 3

        Console.WriteLine($"{new string('*', 20)} Printing Binary Tree Number of Nodes ${new string('*', 20)}");
        Console.WriteLine(binaryTree.CountNodes()); // 10

        Console.WriteLine($"{new string('*', 20)} Printing Binary Tree Number of Leaf Nodes ${new string('*', 20)}");
        Console.WriteLine(binaryTree.CountLeafNodes()); // 4

        Console.WriteLine($"{new string('*', 20)} Printing If a Binary Tree Value Exists ${new string('*', 20)}");
        Console.WriteLine(binaryTree.IsExist(25)); // true
        Console.WriteLine(binaryTree.IsExist(11)); // false

        Console.WriteLine($"{new string('*', 20)} Printing If a Binary Tree is Perfect ${new string('*', 20)}");
        Console.WriteLine(binaryTree.IsPerfect());
        Console.WriteLine($"{new string('*', 20)} Adding some elements to the tree.... ${new string('*', 20)}");
        binaryTree.Insert(20, "LRL");
        binaryTree.Insert(20, "RL");
        binaryTree.Insert(10, "RLL");
        binaryTree.Insert(5, "RLR");
        binaryTree.Insert(60, "RRR");
        Console.WriteLine($"{new string('*', 20)} Printing If a Binary Tree is Perfect ${new string('*', 20)}");
        Console.WriteLine(binaryTree.IsPerfect());
    }
}
