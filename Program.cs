using System;
using System.Collections.Generic;

namespace BinarySearchTree
{
    public class TreeNode
    {
        public int Data;
        public TreeNode Left;
        public TreeNode Right;

        public TreeNode(int data)
        {
            Data = data;
            Left = null;
            Right = null;
        }
    }

    public class BinarySearchTree
    {
        private TreeNode root;

        public BinarySearchTree()
        {
            root = null;
        }

        public void Insert(int data)
        {
            root = InsertRec(root, data);
        }

        private TreeNode InsertRec(TreeNode root, int data)
        {
            if (root == null)
            {
                root = new TreeNode(data);
                return root;
            }

            if (data < root.Data)
                root.Left = InsertRec(root.Left, data);
            else if (data >= root.Data)
                root.Right = InsertRec(root.Right, data);

            return root;
        }

        public bool Search(int key)
        {
            return SearchRec(root, key);
        }

        private bool SearchRec(TreeNode root, int key)
        {
            if (root == null)
                return false;

            if (root.Data == key)
                return true;

            if (key < root.Data)
                return SearchRec(root.Left, key);
            else
                return SearchRec(root.Right, key);
        }

        
        public void CountOccurrencesWithDepth(int key)
        {
            List<int> depths = new List<int>();
            CountOccurrencesWithDepthRec(root, key, 0, depths);

            Console.WriteLine($"Число {key} встречается в дереве {depths.Count} раз(а)");

            if (depths.Count > 0)
            {
                Console.WriteLine("Найден на глубинах: " + string.Join(", ", depths));
            }
        }

        private void CountOccurrencesWithDepthRec(TreeNode root, int key, int currentDepth, List<int> depths)
        {
            if (root == null)
                return;

            if (root.Data == key)
            {
                depths.Add(currentDepth);
            }

            if (key <= root.Data)
                CountOccurrencesWithDepthRec(root.Left, key, currentDepth + 1, depths);
            if (key >= root.Data)
                CountOccurrencesWithDepthRec(root.Right, key, currentDepth + 1, depths);
        }

        public int CountOccurrences(int key)
        {
            return CountOccurrencesRec(root, key);
        }

        private int CountOccurrencesRec(TreeNode root, int key)
        {
            if (root == null)
                return 0;

            int count = 0;
            if (root.Data == key)
                count = 1;

            if (key <= root.Data)
                count += CountOccurrencesRec(root.Left, key);
            if (key >= root.Data)
                count += CountOccurrencesRec(root.Right, key);

            return count;
        }

       
        public void PrintTreeByLevels()
        {
            if (root == null)
            {
                Console.WriteLine("Дерево пустое");
                return;
            }

            Console.WriteLine("\nДерево (по уровням):");
            Console.WriteLine("Уровень 0 (корень):");

            Queue<TreeNode> queue = new Queue<TreeNode>();
            queue.Enqueue(root);
            int currentLevel = 0;
            int nodesInCurrentLevel = 1;
            int nodesInNextLevel = 0;

            while (queue.Count > 0)
            {
                TreeNode currentNode = queue.Dequeue();
                nodesInCurrentLevel--;

                Console.Write($"{currentNode.Data} ");

                if (currentNode.Left != null)
                {
                    queue.Enqueue(currentNode.Left);
                    nodesInNextLevel++;
                }
                if (currentNode.Right != null)
                {
                    queue.Enqueue(currentNode.Right);
                    nodesInNextLevel++;
                }

                if (nodesInCurrentLevel == 0)
                {
                    Console.WriteLine();
                    if (nodesInNextLevel > 0)
                    {
                        currentLevel++;
                        Console.WriteLine($"Уровень {currentLevel}:");
                    }
                    nodesInCurrentLevel = nodesInNextLevel;
                    nodesInNextLevel = 0;
                }
            }
        }

        public void InOrder()
        {
            InOrderRec(root);
            Console.WriteLine();
        }

        private void InOrderRec(TreeNode root)
        {
            if (root != null)
            {
                InOrderRec(root.Left);
                Console.Write(root.Data + " ");
                InOrderRec(root.Right);
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            BinarySearchTree bst = new BinarySearchTree();

            int[] values = new int[10];
            Random rand = new Random();
            for (int i = 0; i < values.Length; i++)
            {
                values[i] = rand.Next(1, 101);
            }
            values[0] = 10;
            values[1] = 10;
            values[2] = 10;
            values[3] = 10;
            values[4] = 10;

            Console.WriteLine("Добавляем значения в дерево: " + string.Join(", ", values));
            foreach (int value in values)
            {
                bst.Insert(value);
            }

            Console.WriteLine("\nДерево (в порядке возрастания):");
            bst.InOrder();

            // Вывод дерева по уровням
            bst.PrintTreeByLevels();

            while (true)
            {
                try
                {
                    Console.WriteLine("\n--- Меню ---");
                    Console.WriteLine("1. Поиск элемента");
                    Console.WriteLine("2. Подсчет вхождений элемента (с глубиной)");
                    Console.WriteLine("3. Показать дерево по уровням");
                    Console.WriteLine("4. Выход");
                    Console.Write("Выберите действие: ");

                    string choice = Console.ReadLine();

                    if (choice == "1")
                    {
                        Console.Write("Введите число для поиска: ");
                        int searchKey = Convert.ToInt32(Console.ReadLine());

                        bool found = bst.Search(searchKey);
                        Console.WriteLine($"Число {searchKey} {(found ? "найдено" : "не найдено")} в дереве");
                    }
                    else if (choice == "2")
                    {
                        Console.Write("Введите число для подсчета вхождений: ");
                        int countKey = Convert.ToInt32(Console.ReadLine());

                        bst.CountOccurrencesWithDepth(countKey);
                    }
                    else if (choice == "3")
                    {
                        bst.PrintTreeByLevels();
                    }
                    else if (choice == "4")
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Неверный выбор. Попробуйте снова.");
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Ошибка: Введите корректное число!");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Произошла ошибка: {ex.Message}");
                }
            }

            Console.WriteLine("Программа завершена.");
        }
    }
}