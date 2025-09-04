using System.Collections;

namespace Advanced02
{

    internal class Program
    {
        #region part 01 Q01
        public static void ReverseArrayList(ArrayList list)
        {
            int left = 0,
                right = list.Count - 1;
            while (left < right)
            {
                // Swap elements
                object temp = list[left];
                list[left] = list[right];
                list[right] = temp;
                left++;
                right--;
            }
        }
        #endregion

        #region part 01 Q02
        public static List<int> GetEvenNumbers(List<int> numbers)
        {
            List<int> evenNumbers = new List<int>();
            foreach (int number in numbers)
            {
                if (number % 2 == 0)
                {
                    evenNumbers.Add(number);
                }
            }
            return evenNumbers;
        }


        #endregion

        #region part 02 Q01
        public static int CountGreater(int[] array, int X)
        {
            int count = 0;
            foreach (int num in array)
            {
                if (num > X)
                    count++;
            }
            return count;
        }
        #endregion

        #region part 02 Q02
        public static bool IsPalindrome(int[] array)
        {
            int count = 0;
            int left = 0,
                right = array.Length - 1;
            while (left < right)
            {
                if (array[left] != array[right])
                    return false;
                left++;
                right--;
            }
            return true;

        }

        #endregion

        #region part 02 Q03
        public static Queue<int> ReverseQueue(Queue<int> queue)
        {
            Stack<int> stack = new Stack<int>();
            while (queue.Count > 0)
                stack.Push(queue.Dequeue());
            while (stack.Count > 0)
                queue.Enqueue(stack.Pop());
            return queue;
        }

        #endregion

        #region part 02 Q04
        public static bool IsBalanced(string str)
        {
            Stack<char> stack = new Stack<char>();
            foreach (char ch in str)
            {
                if (ch == '(' || ch == '{' || ch == '[')
                {
                    stack.Push(ch);
                }
                else if (ch == ')' || ch == '}' || ch == ']')
                {
                    if (stack.Count == 0)
                        return false;
                    char top = stack.Pop();
                    if ((ch == ')' && top != '(') ||
                        (ch == '}' && top != '{') ||
                        (ch == ']' && top != '['))
                        return false;
                }
            }
            return stack.Count == 0;
        }
        #endregion

        #region part 02 Q05
        public static int[] RemoveDuplicates(int[] arr)
        {
            HashSet<int> set = new HashSet<int>(arr);
            return new List<int>(set).ToArray();
            //return arr.Distinct().ToArray();
        }
        #endregion

        #region part 02 Q06
        public static void RemoveOdds(ArrayList List)
        {
            for (int i = List.Count - 1; i >= 0; i--)
            {
                if (List[i] is int num && num % 2 != 0)
                {
                    List.RemoveAt(i);
                }
            }

        }


        #endregion

        #region part 02 Q08
        public static void SearchStack(Stack<int> stack, int target)
        {
            int count = 0;
            foreach (int item in stack)
            {
                count++;
                if (item == target)
                {
                    Console.WriteLine($"Found {target} at position {count} from the top.");
                    return;
                }
            }
            Console.WriteLine($"{target} not found in the stack.");
        }
        #endregion

        #region part 02 Q09
        static int[] ArrayIntersection(int[] nums1, int[] nums2)
        {
            Dictionary<int, int> counts = new Dictionary<int, int>();
            List<int> result = new List<int>();

            foreach (int num in nums1)
            {
                if (counts.ContainsKey(num))
                    counts[num]++;
                else
                    counts[num] = 1;
            }

            foreach (int num in nums2)
            {
                if (counts.ContainsKey(num) && counts[num] > 0)
                {
                    result.Add(num);
                    counts[num]--;
                }
            }

            return result.ToArray();
        }
        #endregion



        static void Main(string[] args)
        {


            #region part 02 Q07
            Queue<object> queue = new Queue<object>();
            queue.Enqueue(1);
            queue.Enqueue("Apple");
            queue.Enqueue(5.28);
            #endregion


            #region part 01 Q01 Test
            ArrayList arrayList = new ArrayList() { 1, 2, 3, 4, 5 };
            Console.WriteLine("Original ArrayList:");
            foreach (var item in arrayList)
            {
                Console.Write(item + " ");
            }


            #endregion

            #region part 01 Q02 Test

            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6 };
            List<int> evenNumbers = GetEvenNumbers(numbers);
            Console.Write("Even Numbers:");
            foreach (int num in evenNumbers)
            {
                Console.Write(num + " ");
            }


            #endregion

            #region part 02 Q01 Test
            int[] array = { 1, 3, 5, 7, 9 };
            int X = 4;
            int greaterCount = CountGreater(array, X);
            Console.WriteLine($"\nCount of elements greater than {X}: {greaterCount}");
            #endregion

            #region part 02 Q02 Test
            int[] palindromeArray = { 1, 2, 3, 2, 1 };
            bool isPalindrome = IsPalindrome(palindromeArray);
            Console.WriteLine($"Is Palindrome: {isPalindrome}");
            #endregion

            #region part 02 Q03 Test
            Queue<int> intQueue = new Queue<int>();
            intQueue.Enqueue(1);
            intQueue.Enqueue(2);
            intQueue.Enqueue(3);
            Queue<int> reversedQueue = ReverseQueue(intQueue);
            Console.Write("Reversed Queue: ");
            foreach (int num in reversedQueue)
            {
                Console.Write(num + " ");
            }
            #endregion

            #region part 02 Q04 Test
            string testString = "{[()]}";
            bool balanced = IsBalanced(testString);
            Console.WriteLine($"\nIs Balanced: {balanced}");
            #endregion

            #region part 02 Q05 Test
            int[] arrayWithDuplicates = { 1, 2, 2, 3, 4, 4, 5 };
            int[] uniqueArray = RemoveDuplicates(arrayWithDuplicates);
            Console.Write("Array after removing duplicates: ");
            foreach (int num in uniqueArray)
            {
                Console.Write(num + " ");
            }
            #endregion

            #region part 02 Q06 Test
            ArrayList mixedList = new ArrayList() { 1, 2, 3, 4, 5, 6, "Hello", 7.5 };
            RemoveOdds(mixedList);
            Console.Write("\nArrayList after removing odd integers: ");
            foreach (var item in mixedList)
            {
                Console.Write(item + " ");
            }
            #endregion

            #region part 02 Q08 Test
            Stack<int> intStack = new Stack<int>();
            intStack.Push(10);
            intStack.Push(20);
            intStack.Push(30);
            SearchStack(intStack, 20);
            #endregion

            #region part 02 Q09 Test
            int[] nums1 = { 1, 2, 2, 1 };
            int[] nums2 = { 2, 2 };
            int[] intersection = ArrayIntersection(nums1, nums2);
            Console.Write("\nArray Intersection: ");
            foreach (int num in intersection)
            {
                Console.Write(num + " ");
            }
            #endregion

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();



        }
    }
}
