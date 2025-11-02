namespace ADV04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region task01
            //int[] arr = { 1, 2, 2, 3, 4, 4, 4, 5 };

            //    Dictionary<int, int> frequency = new Dictionary<int, int>();

            //    foreach (int num in arr)
            //    {
            //        if (frequency.ContainsKey(num))
            //            frequency[num]++; 
            //        else
            //            frequency[num] = 1; 
            //    }

            //    Console.WriteLine("Element -> Frequency");
            //    foreach (var item in frequency)
            //    {
            //        Console.WriteLine($"{item.Key} -> {item.Value}");
            //    }
            #endregion
            #region task02
            //    Dictionary<string, int> scores = new Dictionary<string, int>()
            //{
            //    { "Ahmed", 85 },
            //    { "Mona", 92 },
            //    { "Sara", 77 },
            //    { "Ali", 93 },
            //    { "Omar", 88 }
            //};


            //    var maxPair = scores.OrderByDescending(x => x.Value).First();

            //    Console.WriteLine($"Key with highest value: {maxPair.Key}");
            //    Console.WriteLine($"Value: {maxPair.Value}");
            #endregion
            #region task03
            //    Dictionary<string, string> fruits = new Dictionary<string, string>()
            //{
            //    { "key1", "apple" },
            //    { "key2", "banana" },
            //    { "key3", "apple" }
            //};

            //    Console.Write("Enter target value: ");
            //    string targetValue = Console.ReadLine();

            //    var matchedKeys = fruits
            //        .Where(x => x.Value == targetValue)
            //        .Select(x => x.Key)
            //        .ToList();

            //    if (matchedKeys.Count > 0)
            //    {
            //        Console.WriteLine("Keys with the target value:");
            //        foreach (var key in matchedKeys)
            //            Console.WriteLine(key);
            //    }
            //    else
            //    {
            //        Console.WriteLine("Key not found");
            //    }
            #endregion
            #region task04

            //string[] words = { "eat", "tea", "tan", "ate", "nat", "bat" };

            //Dictionary<string, List<string>> groups = new Dictionary<string, List<string>>();

            //foreach (string word in words)
            //{
            //    char[] chars = word.ToCharArray();
            //    Array.Sort(chars);
            //    string sortedWord = new string(chars);

            //    if (!groups.ContainsKey(sortedWord))
            //        groups[sortedWord] = new List<string>();

            //    groups[sortedWord].Add(word);
            //}

            //Console.WriteLine("Grouped Anagrams:");
            //foreach (var group in groups.Values)
            //{
            //    Console.WriteLine($"[{string.Join(", ", group)}]");
            //}

            #endregion
            #region task05
            //int[] nums = { 1, 2, 3, 4, 5, 2 };

            //HashSet<int> seen = new HashSet<int>();
            //bool hasDuplicate = false;

            //foreach (int num in nums)
            //{
            //    if (seen.Contains(num))
            //    {
            //        hasDuplicate = true;
            //        break;
            //    }
            //    seen.Add(num);
            //}

            //if (hasDuplicate)
            //    Console.WriteLine("Array contains duplicates");
            //else
            //    Console.WriteLine("No duplicates found");
            #endregion
            #region task06
            //SortedDictionary<int, string> students = new SortedDictionary<int, string>();

            //students.Add(102, "Ahmed");
            //students.Add(101, "Mona");
            //students.Add(103, "Sara");

            //Console.WriteLine("All Students (sorted by ID):");
            //foreach (var s in students)
            //{
            //    Console.WriteLine($"ID: {s.Key}, Name: {s.Value}");
            //}

            //Console.WriteLine("\nEnter student ID to retrieve:");
            //int id = int.Parse(Console.ReadLine());

            //if (students.ContainsKey(id))
            //    Console.WriteLine($"Student name: {students[id]}");
            //else
            //    Console.WriteLine("Student not found");

            //Console.WriteLine("\nEnter student ID to remove:");
            //int removeId = int.Parse(Console.ReadLine());

            //if (students.Remove(removeId))
            //    Console.WriteLine("Student removed successfully");
            //else
            //    Console.WriteLine("Student ID not found");

            //Console.WriteLine("\nUpdated Students List:");
            //foreach (var s in students)
            //{
            //    Console.WriteLine($"ID: {s.Key}, Name: {s.Value}");
            //}

            #endregion
            #region task07
            //SortedList<int, string> employees = new SortedList<int, string>();

            //employees.Add(103, "Ahmed");
            //employees.Add(101, "Mona");
            //employees.Add(102, "Omar");

            //Console.WriteLine("Employee Directory (sorted by ID):");
            //foreach (var emp in employees)
            //{
            //    Console.WriteLine($"ID: {emp.Key}, Name: {emp.Value}");
            //}

            //Console.WriteLine("\nEnter employee ID to retrieve:");
            //int id = int.Parse(Console.ReadLine());

            //if (employees.ContainsKey(id))
            //    Console.WriteLine($"Employee name: {employees[id]}");
            //else
            //    Console.WriteLine("Employee not found");

            //Console.WriteLine("\nEnter employee ID to remove:");
            //int removeId = int.Parse(Console.ReadLine());

            //if (employees.Remove(removeId))
            //    Console.WriteLine("Employee removed successfully");
            //else
            //    Console.WriteLine("Employee ID not found");

            //Console.WriteLine("\nUpdated Employee Directory:");
            //foreach (var emp in employees)
            //{
            //    Console.WriteLine($"ID: {emp.Key}, Name: {emp.Value}");
            //}
            #endregion
            #region task08
            //int[] arr = { 1, 2, 4, 6 }; // Example input
            //int N = 6;

            //HashSet<int> numbers = new HashSet<int>(arr);

            //Console.WriteLine("Missing numbers:");
            //for (int i = 1; i <= N; i++)
            //{
            //    if (!numbers.Contains(i))
            //        Console.WriteLine(i);
            //}
            #endregion
            #region task09
            //List<int> numbers = new List<int> { 1, 2, 2, 3, 4, 4, 5 };

            //HashSet<int> uniqueNumbers = new HashSet<int>(numbers);

            //Console.WriteLine("Unique numbers:");
            //foreach (var n in uniqueNumbers)
            //{
            //    Console.WriteLine(n);
            //}
            #endregion
            #region task010
            //    Dictionary<string, string> original = new Dictionary<string, string>()
            //{
            //    { "A", "Apple" },
            //    { "B", "Banana" },
            //    { "C", "Cherry" }
            //};

            //    Dictionary<string, string> swapped = new Dictionary<string, string>();

            //    foreach (var pair in original)
            //    {
            //        swapped[pair.Value] = pair.Key;
            //    }

            //    Console.WriteLine("Swapped Hashtable:");
            //    foreach (var item in swapped)
            //    {
            //        Console.WriteLine($"{item.Key} -> {item.Value}");
            //    }
            #endregion
            #region task011
            //HashSet<int> set1 = new HashSet<int> { 1, 2, 3, 4 };
            //HashSet<int> set2 = new HashSet<int> { 3, 4, 5, 6 };

            //HashSet<int> unionSet = new HashSet<int>(set1);
            //unionSet.UnionWith(set2);

            //Console.WriteLine("Union of two sets:");
            //foreach (int n in unionSet)
            //{
            //    Console.WriteLine(n);
            //}
            #endregion
            #region task012
            //    Dictionary<string, int> dict = new Dictionary<string, int>()
            //{
            //    { "apple", 1 },
            //    { "animal", 2 },
            //    { "airport", 3 },
            //    { "banana", 4 }
            //};

            //    Console.Write("Enter target character: ");
            //    char targetChar = Console.ReadLine()[0]; 

            //    int count = dict.Keys.Count(k => k.StartsWith(targetChar.ToString(), StringComparison.OrdinalIgnoreCase));

            //    Console.WriteLine($"Number of keys starting with '{targetChar}': {count}");

            #endregion
            #region task013
            //SortedSet<int> numbers = new SortedSet<int> { 2, 5, 8, 10, 12, 15 };

            //Console.Write("Enter target number: ");
            //int target = int.Parse(Console.ReadLine());

            //List<int> greaterNumbers = new List<int>();

            //foreach (int num in numbers)
            //{
            //    if (num > target)
            //        greaterNumbers.Add(num);
            //}

            //if (greaterNumbers.Count > 0)
            //{
            //    Console.WriteLine("Numbers greater than target:");
            //    foreach (var n in greaterNumbers)
            //        Console.WriteLine(n);
            //}
            //else
            //{
            //    Console.WriteLine("No numbers greater than the target.");
            //}

            #endregion
            #region task014
        //    SortedList<int, int> numbers = new SortedList<int, int>()
        //{
        //    { 1, 10 },
        //    { 2, 15 },
        //    { 3, 20 },
        //    { 4, 25 },
        //    { 5, 30 }
        //};

        //    List<int> evenValueKeys = new List<int>();

        //    foreach (var pair in numbers)
        //    {
        //        if (pair.Value % 2 == 0)
        //            evenValueKeys.Add(pair.Key);
        //    }

        //    if (evenValueKeys.Count > 0)
        //    {
        //        Console.WriteLine("Keys with even values:");
        //        foreach (var key in evenValueKeys)
        //            Console.WriteLine(key);
        //    }
        //    else
        //    {
        //        Console.WriteLine("No even values found.");
        //    }

            #endregion
        }


    }
}

