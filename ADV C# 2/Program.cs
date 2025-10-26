using System.Collections;

namespace ADV_C__2
{
    internal class Program
    {
        //static void ReverseQueue(Queue<int> queue)
        //{
        //    Stack<int> stack = new Stack<int>();

        //    while (queue.Count > 0)
        //    {
        //        stack.Push(queue.Dequeue());
        //    }

        //    while (stack.Count > 0)
        //    {
        //        queue.Enqueue(stack.Pop());
        //    }
        //}

        //static bool IsBalanced(string expression)
        //{
        //    Stack<char> stack = new Stack<char>();

        //    foreach (char ch in expression)
        //    {
        //        if (ch == '(' || ch == '[' || ch == '{')
        //        {
        //            stack.Push(ch);
        //        }
        //        else if (ch == ')' || ch == ']' || ch == '}')
        //        {
        //            if (stack.Count == 0)
        //                return false; 

        //            char top = stack.Pop();

        //            if ((ch == ')' && top != '(') ||
        //                (ch == ']' && top != '[') ||
        //                (ch == '}' && top != '{'))
        //            {
        //                return false;
        //            }
        //        }
        //    }

        //    return stack.Count == 0;
        //}

        //static void RemoveOddNumbers(ArrayList list)
        //{
        //    ArrayList evenNumbers = new ArrayList();

        //    foreach (int num in list)
        //    {
        //        if (num % 2 == 0)
        //            evenNumbers.Add(num);
        //    }

        //    list.Clear();
        //    foreach (int num in evenNumbers)
        //    {
        //        list.Add(num);
        //    }
        //}

        //static void SearchInStack(Stack<int> stack, int target)
        //{
        //    int count = 0;
        //    bool found = false;

        //    foreach (int item in stack)
        //    {
        //        count++;
        //        if (item == target)
        //        {
        //            found = true;
        //            Console.WriteLine($"Target was found successfully and the count = {count}");
        //            break;
        //        }
        //    }

        //    if (!found)
        //    {
        //        Console.WriteLine("Target was not found");
        //    }
        //}

        static void ReverseFirstKElements(Queue<int> queue, int K)
        {
            if (queue == null || K <= 0 || K > queue.Count)
            {
                Console.WriteLine("Invalid input.");
                return;
            }

            Stack<int> stack = new Stack<int>();

            for (int i = 0; i < K; i++)
            {
                stack.Push(queue.Dequeue());
            }

            while (stack.Count > 0)
            {
                queue.Enqueue(stack.Pop());
            }

            int remaining = queue.Count - K;
            for (int i = 0; i < remaining; i++)
            {
                queue.Enqueue(queue.Dequeue());
            }
        }
        static void Main(string[] args)
        {

            //string[] firstLine = Console.ReadLine().Split();
            //int n = int.Parse(firstLine[0]);
            //int q = int.Parse(firstLine[1]);

            //int[] arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

            //for (int i = 0; i < q; i++)
            //{
            //    int x = int.Parse(Console.ReadLine());
            //    int count = 0;

            //    foreach (int num in arr)
            //    {
            //        if (num > x)
            //            count++;
            //    }

            //    Console.WriteLine(count);

            //=================================

            //int n = int.Parse(Console.ReadLine()); 
            //int[] arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

            //bool isPalindrome = true;

            //int left = 0;
            //int right = n - 1;

            //while (left < right)
            //{
            //    if (arr[left] != arr[right])
            //    {
            //        isPalindrome = false;
            //        break;
            //    }

            //    left++;
            //    right--;
            //}

            //if (isPalindrome)
            //    Console.WriteLine("YES");
            //else
            //    Console.WriteLine("NO");

            //=================================

            //Queue<int> queue = new Queue<int>();
            //queue.Enqueue(10);
            //queue.Enqueue(20);
            //queue.Enqueue(30);
            //queue.Enqueue(40);

            //Console.WriteLine("Original Queue: " + string.Join(", ", queue));

            //ReverseQueue(queue);

            //Console.WriteLine("Reversed Queue: " + string.Join(", ", queue));

            //=================================

            //string input = "[()]{ }".Replace(" ", ""); 

            //if (IsBalanced(input))
            //    Console.WriteLine("Balanced");
            //else
            //    Console.WriteLine("Not Balanced");

            //=================================

            //ArrayList numbers = new ArrayList() { 1, 2, 3, 4, 5, 6, 7 };

            //Console.WriteLine("Original ArrayList:");
            //foreach (int num in numbers)
            //    Console.Write(num + " ");

            //RemoveOddNumbers(numbers);

            //Console.WriteLine("\nArrayList after removing odd numbers:");
            //foreach (int num in numbers)
            //    Console.Write(num + " ");

            //=================================

            //Queue<object> queue = new Queue<object>();

            //queue.Enqueue(1);          
            //queue.Enqueue("Apple");    
            //queue.Enqueue(5.28);       

            //Console.WriteLine("Queue elements:");

            //foreach (var item in queue)
            //{
            //    Console.WriteLine($"{item} (Type: {item.GetType().Name})");
            //}

            //=================================

            //Stack<int> stack = new Stack<int>();

            //stack.Push(10);
            //stack.Push(20);
            //stack.Push(30);
            //stack.Push(40);
            //stack.Push(50);

            //Console.WriteLine("Stack elements (top to bottom):");
            //foreach (int num in stack)
            //{
            //    Console.Write(num + " ");
            //}

            //Console.WriteLine("\n\nEnter the target number to search for:");
            //int target = int.Parse(Console.ReadLine());

            //SearchInStack(stack, target);

            //=================================

            Queue<int> queue = new Queue<int>(new int[] { 1, 2, 3, 4, 5 });

            Console.Write("Enter K: ");
            int K = int.Parse(Console.ReadLine());

            Console.WriteLine("Original Queue: " + string.Join(", ", queue));

            ReverseFirstKElements(queue, K);

            Console.WriteLine("Queue after reversing first " + K + " elements: " + string.Join(", ", queue));
        }
    }
    
}
