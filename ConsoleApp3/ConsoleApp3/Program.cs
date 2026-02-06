// Online C# Editor for free
// Write, Edit and Run your C# code using C# Online Compiler

using System;

public class HelloWorld
{
    public static void Main(string[] args)
    {
        int num = 4513;

        string[] units = { "zero", "one", "Two", "Three", "Four", "Five", "six", "Seven", "Eight", "Nine" };
        string[] units3 = { "","", "Twenty", "Thirty", "Fourty", "Fifty", "Sixty", "Seventty", "Eighty", "Ninty" };
        string[] units2 = { "Ten","Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen" };
        string result = "";
        if (num >= 1000)
        {
            result += units[num / 1000] + " Thousand ";
            num %= 1000;
        }
        if (num >= 100)
        {
            result += units[num / 100] + " Hundrend ";
            num %= 100;
        }
        if (num >= 20)
        {
            result += units3[num /10] + " ";
            num %= 10;
        }
        else if (num >= 10)
        {
            result += units3[num - 10] + " ";
            num = 0;
        }
        if(num > 0 )
        {
            result += units[num] + " ";
       
        }
            
            Console.Write(result.Trim());
    }
}