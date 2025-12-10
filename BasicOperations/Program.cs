using System;

public class Node
{
    public int Value;
    public Node Left;
    public Node Right;

    public Node(int value)
    {
        Value = value;
        Left = null;
        Right = null;
    }
}

public class BinarySearchTree
{
    public Node Root;

    public BinarySearchTree()
    {
        Root = null;
    }

    // INSERTION
    public void Insert(int value)
    {
        Root = InsertRec(Root, value);
    }

    private Node InsertRec(Node root, int value)
    {
        if (root == null)
        {
            return new Node(value);
        }

        if (value < root.Value)
        {
            root.Left = InsertRec(root.Left, value);
        }
        else if (value > root.Value)
        {
            root.Right = InsertRec(root.Right, value);
        }

        return root;
    }

    // SEARCH
    public bool Search(int value)
    {
        return SearchRec(Root, value);
    }

    private bool SearchRec(Node root, int value)
    {
        if (root == null)
            return false;

        if (value == root.Value)
            return true;

        if (value < root.Value)
            return SearchRec(root.Left, value);
        else
            return SearchRec(root.Right, value);
    }

    // DELETION
    public void Delete(int value)
    {
        Root = DeleteRec(Root, value);
    }

    private Node DeleteRec(Node root, int value)
    {
        if (root == null)
            return root;

        if (value < root.Value)
        {
            root.Left = DeleteRec(root.Left, value);
        }
        else if (value > root.Value)
        {
            root.Right = DeleteRec(root.Right, value);
        }
        else
        {
            // Node with only one child or no child
            if (root.Left == null)
                return root.Right;
            else if (root.Right == null)
                return root.Left;

            // Node with two children: get inorder successor
            root.Value = MinValue(root.Right);

            // Delete the inorder successor
            root.Right = DeleteRec(root.Right, root.Value);
        }

        return root;
    }

    private int MinValue(Node root)
    {
        int min = root.Value;
        while (root.Left != null)
        {
            min = root.Left.Value;
            root = root.Left;
        }
        return min;
    }

    // Print InOrder Traversal for testing
    public void InOrder(Node root)
    {
        if (root != null)
        {
            InOrder(root.Left);
            Console.Write(root.Value + " ");
            InOrder(root.Right);
        }
    }
}

// Example usage
public class Program
{
    public static void Main()
    {
        BinarySearchTree bst = new BinarySearchTree();

        bst.Insert(50);
        bst.Insert(30);
        bst.Insert(20);
        bst.Insert(40);
        bst.Insert(70);
        bst.Insert(60);
        bst.Insert(80);

        Console.WriteLine("InOrder traversal:");
        bst.InOrder(bst.Root);
        Console.WriteLine();

        Console.WriteLine("Search 40: " + bst.Search(40));
        Console.WriteLine("Search 90: " + bst.Search(90));

        Console.WriteLine("Deleting 20...");
        bst.Delete(20);
        bst.InOrder(bst.Root);
        Console.WriteLine();

        Console.WriteLine("Deleting 30...");
        bst.Delete(30);
        bst.InOrder(bst.Root);
        Console.WriteLine();

        Console.WriteLine("Deleting 50...");
        bst.Delete(50);
        bst.InOrder(bst.Root);
        Console.WriteLine();
    }
}

