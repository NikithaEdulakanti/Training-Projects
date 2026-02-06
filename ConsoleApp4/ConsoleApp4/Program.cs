////using System;
////using System.Numerics;
////class Program
////{
////    static void Main()
////    {
////        int[] arr = { 10, 5, 3, 4, 3, 5, 6 };
////        int flag = 0;
////        for (int i = 0; i < arr.Length; i++)
////        {
////            for (int j = 0; j < arr.Length; j++)
////            {
////                if (arr[i] == arr[j])
////                    flag = 1;
////                    break;
////            }
////        }
////        if(flag == 1)
////        {
////            Console.WriteLine($"First repeated element found:{arr[j]}");
////            //Console.WriteLine($"First repeated is:{arr[i]},index is :{i}");

////        }
////}
////code for finding first repeated element in an array
//using System;
//class Program
//{
//    static void Main()
//    {
//        int[] arr = { 10, 5, 3, 4, 3, 6, 10 };
//        int flag = 0;
//        int nonrepeatedElement = -1;
//        for (int i = 0; i < arr.Length; i++)
//        {
//            for (int j = i + 1; j < arr.Length; j++)
//            {
//                if (arr[i] != arr[j])
//                {
//                    flag = 1;
//                    nonrepeatedElement = arr[i];
//                    break;
//                }
//            }
//            if (flag == 1)
//            {
//                break;
//            }
//        }
//        if (flag == 1)
//        {
//            Console.WriteLine($"First repeated element found: {nonrepeatedElement}");
//            Console.WriteLine($"First repeated is: {nonrepeatedElement}, index is : {Array.IndexOf(arr, nonrepeatedElement)}");
//        }
//        else
//        {
//            Console.WriteLine("No repeated elements found.");
//        }
//    }
//}
//code for finding first non-repeated element in an array
using System;
class Program
{
    static void Main()
    {
        int[] arr = { 10, 5, 3, 4, 3, 6, 10 };
        int flag = 0;
        int nonrepeatedElement = -1;
        for (int i = 0; i < arr.Length; i++)
        {
            flag = 0; // Reset flag for each new element
            for (int j = 0; j < arr.Length; j++)
            {
                if (i != j && arr[i] == arr[j])
                {
                    flag = 1; // Element is repeated
                    break;
                }
            }
            if (flag == 0)
            {
                nonrepeatedElement = arr[i];
                break;
            }
        }
        if (nonrepeatedElement != -1)
        {
            Console.WriteLine($"First non-repeated element found: {nonrepeatedElement}");
            Console.WriteLine($"First non-repeated is: {nonrepeatedElement}, index is : {Array.IndexOf(arr, nonrepeatedElement)}");
        }
        else
        {
            Console.WriteLine("No non-repeated elements found.");
        }
    }
}