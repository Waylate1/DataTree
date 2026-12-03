using System.Runtime.InteropServices;

namespace DataTree
{
    public class Program
    {
        static void Main(string[] args)
        {

            int[] arr = { 1, 2, 3 };

            Node<int> root = new Node<int>(3);
            root = root.Insert(2);
            root = root.Insert(1);
            root = root.Insert(4);
            root = root.Insert(42);
            root = root.Insert(50);
            root = root.Insert(30);
            root = root.Insert(20);
            root = root.Insert(15);
            root = root.Insert(10);
            root = root.Insert(11);
            root = root.Insert(28);
            root = root.Insert(31);
            root = root.Insert(49);
            root = root.Insert(55);
            root = root.Insert(56);

            root = root.Delete(20);
            root = root.Delete(49);
            root = root.Delete(3);

            root.PrintTreeDFS();




        }
    }
}
