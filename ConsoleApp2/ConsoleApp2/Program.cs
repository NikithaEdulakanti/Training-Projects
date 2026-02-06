//program for moving all zeros to the end of an array
//using System;
//class Program
//{
//    static void Main()
//    {

//        int[] arr = { 0, 5, 0, 3, 0, 2, 8, 0, 1 };
//        int n = arr.Length;
//        for (int i = 0; i < n; i++)
//        {
//            if (arr[i] == 0)
//            {
//                for (int j = i + 1; j < n; j++)
//                {
//                    if (arr[j] != 0)
//                    {
//                        // Swap arr[i] and arr[j]
//                        (arr[i], arr[j]) = (arr[j], arr[i]);
//                        break;
//                    }
//                }
//            }
//        }
//        Console.WriteLine(string.Join(", ", arr));
//    }

//}

////program for most frequent element in an array
//using System;   
//class Program
//{
//    static void Main()
//    {
//        int[] arr = { 3, 5, 2, 5, 3, 5, 8, 3, 5 }; 
//        int n = arr.Length;
//        int maxCount = 0;
//        int mostFrequent = arr[0];
//        for (int i = 0; i < n; i++)
//        {
//            int count = 0;
//            for (int j = 0; j < n; j++)
//            {
//                if (arr[j] == arr[i])
//                {
//                    count++;
//                }
//            }
//            if (count > maxCount)
//            {
//                maxCount = count;
//                mostFrequent = arr[i];
//            }
//        }
//        Console.WriteLine($"Most frequent element is {mostFrequent} with count {maxCount}");
//    }
//}

//program fo adding two sorted arrays in another sorted array
//using System;
//class Program
//{
//    static void Main()
//    {
//        int[] arr1 = { 1, 3, 5, 7,9 };
//        int[] arr2 = { 2, 4, 6, 8,10,11 };
//        int n1 = arr1.Length;
//        int n2 = arr2.Length;
//        int[] merged = new int[n1 + n2];
//        int i = 0, j = 0, k = 0;
//        while (i < n1 && j < n2)
//        {
//            if (arr1[i] < arr2[j])
//            {
//                merged[k++] = arr1[i++];
//            }
//            else
//            {
//                merged[k++] = arr2[j++];
//            }
//        }
//        while (i < n1)
//        {
//            merged[k++] = arr1[i++];
//        }
//        while (j < n2)
//        {
//            merged[k++] = arr2[j++];
//        }
//        Console.WriteLine(string.Join(", ", merged));
//    }
//}
// Online C# Editor for free
// Write, Edit and Run your C# code using C# Online Compiler

//using System;

//public class HelloWorld
//{
//    public static void Main(string[] args)
//    {
//        string text = "Hello World 2024";
//        string text1= text.ToLower;
//        int count = 0;
//        int count1 = 0;
//        foreach (char ch in text)
//        {
//            if (ch == 'A' || ch == 'E' || ch == 'I' || ch == 'O' || ch == 'U' )
//            {
//                count++;
//            }
//            else
//            {
//                count1++;
//            }
//        }
//        Console.WriteLine($"vowels:{count},constants:{count1}");
//    }
//}
using System;
class Program
{
    static void Main()
    {
        string text = "Hello World 2024"; int vowels = 0, consonants = 0;
        foreach (char ch in text.ToLower() ) if ("aeiou".Contains(ch)) vowels++; else if (char.IsLetter(ch)) consonants++;
        Console.WriteLine($"Vowels: {vowels}, Consonants: {consonants}");
    }
}


