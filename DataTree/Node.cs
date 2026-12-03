using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Net.NetworkInformation;
using System.Net.WebSockets;
using System.Text;
using System.Threading.Tasks;

namespace DataTree
{
    public class Node<T> where T : IComparable<T>
    {

        public delegate void TraversalOpperation(Node<T> current);
        public Node<T>? Right = null;
        public Node<T>? Left = null;

        public T Data;

        public Node(T data)
        {
            this.Data = data;
        }


        public Node(T[] arr)
        {
            if (arr.Length > 0)
            {
                Array.Sort(arr);

                var med = (int)Math.Floor((decimal)arr.Length / 2);

                this.Data = arr[med];

                var arrLeft = arr[..med];
                var arrRight = arr[(med + 1)..];
                if (arrLeft.Length > 0)
                {
                    this.Left = new Node<T>(arrLeft);
                }
                if (arrRight.Length > 0)
                {
                    this.Right = new Node<T>(arrRight);
                }
            }

        }

        public Node<T> RotateRight()
        {
            var newRoot = this.Left;

            this.Left = newRoot.Right;

            newRoot.Right = this;
            return newRoot;
        }

        public Node<T> RotateLeft()
        {
            var newRoot = this.Right;

            this.Right = newRoot.Left;

            newRoot.Left = this;

            return newRoot;
        }

        public void PrintTreeDFS()
        {
            DFS((current) => Console.WriteLine(current.Data));
        }

        public void DFS(TraversalOpperation to)
        {
            to(this);
            if (this.Left != null)
            {
                this.Left.DFS(to);
            }
            if (this.Right != null)
            {
                this.Right.DFS(to);
            }
        }

        public Node<T> Insert(T interloper)
        {
            Node<T> n = new Node<T>(interloper);
            return this.Insert(n);
        }

        public Node<T> Insert(Node<T> interloper)
        {
            var root = this;

            int compared = this.Data.CompareTo(interloper.Data);
            if (compared < 0)
            {
                if(this.Right == null)
                {
                    this.Right = interloper;
                }
                else
                {
                   root.Right = this.Right.Insert(interloper);
                }
            }
            else
            {
                if (this.Left == null)
                {
                    this.Left = interloper;
                }
                else
                {
                   root.Left = this.Left.Insert(interloper);
                }
            }

            var balance = this.BalanceFactor();

            if(balance > 1)
            {
                root = this.RotateLeft();
            }else if(balance < -1)
            {
                root = this.RotateRight();
            }

            return root;
        }

        public Node<T> Successor()
        {
            var root = this;

            if (this.Right == null)
            {
                return null;
            }
            else
            {
                root = root.Right;
            }

            while (root.Left != null)
            {
                root = root.Left;
            }

            return root;
        }

        
        public Node<T> Delete(T target)
        {
            var root = this;

            int compared = this.Data.CompareTo(target);

            if (compared > 0)
            {
                if (this.Left != null)
                {
                    root.Left = this.Left.Delete(target);
                }
            }
            else if (compared < 0)
            {
                if (this.Right != null)
                {
                    root.Right = this.Right.Delete(target);
                }
            }
            else
            {
                if (this.Left == null && this.Right == null)
                {
                    return null;
                }

                if (this.Left == null && this.Right != null)
                {
                    return this.Right;
                }

                if (this.Right == null && this.Left != null)
                {
                    return this.Left;
                }

                Node<T> successor = this.Successor();

                if (successor == null)
                {
                    return null;
                }

                if (successor != null)
                {
                    root.Data = successor.Data;
                    root.Right = this.Right.Delete(successor.Data);
                }

                var balance = root.BalanceFactor();

                if (balance > 1)
                {
                    if (root.Right.BalanceFactor() < 0)
                    {
                        root.Right = root.Right.RotateRight();
                    }

                    root = root.RotateLeft();
                }
                else if (balance < -1)
                {
                    if (root.Left.BalanceFactor() > 0)
                    {
                        root.Left = root.Left.RotateLeft();
                    }

                    root = root.RotateRight();
                }
            }
            return root;
        }

        public Node<T> Find(T target)
        {
            int compared = this.Data.CompareTo(target);
            if(compared == 0)
            {
                return this;
            }else if (compared < 0)
            {
                if (this.Right != null)
                {
                    return this.Right.Find(target);
                }
                else { return null; }
            } else
            {
                if (this.Left != null)
                {
                    return this.Left.Find(target);
                }
                else { return null; }
            }
        }

        public int BalanceFactor()
        {
            int leftHeight = 0;
            int rightHeight = 0;

            if (this.Left != null)
            {
                leftHeight = this.Left.FindHeight();
            }

            if (this.Right != null)
            {
                rightHeight = this.Right.FindHeight();
            }

            return rightHeight - leftHeight;
        }

        public int FindHeight()
        {
            int leftHeight = 0;
            int rightHeight = 0;

           if (this.Left != null)
            {
                leftHeight = this.Left.FindHeight();
            }

           if (this.Right != null)
            {
                rightHeight = this.Right.FindHeight();
            }

            return Math.Max(leftHeight, rightHeight) + 1;
        }

    

        public void PrintTreeBFS()
        {
            this.BFS((current) => Console.Write(current.Data));
        } 

    public void BFS(TraversalOpperation to)
        {
            Queue<Node<T>> Q = new Queue<Node<T>>();

            Queue<Node<T>> visited = new Queue<Node<T>>();

            visited.Enqueue(this);
            to(this);

            Q.Enqueue(this);

            while(Q.Count > 0)
            {
                var current = Q.Dequeue();
                if(!visited.Contains(current))
                {
                    visited.Enqueue(current);
                    to(current);
                }
                if(current.Left != null && !visited.Contains(current.Left))
                {
                    Q.Enqueue(current.Left);
                }
                if (current.Right != null && !visited.Contains(current.Right))
                {
                    Q.Enqueue(current.Right);
                }
                
            }
        }
    }

}
