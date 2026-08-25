using System;   

namespace DEPI_Session3
{
    class Program
    {
   
        static void Main(string[] args)
        {

            #region 1- Write a program that takes a number from the user then print yes if that number can be divided by 3 and 4 otherwise print no

            //Console.Write("Input: ");
            //int num = int.Parse(Console.ReadLine());
            //Console.WriteLine(num % 3 == 0 && num % 4 == 0 ? "Output: Yes" : "Output: No");
            #endregion

            #region 2- Write a program that allows the user to insert an integer then print negative if it is negative number otherwise print positive

            //Console.Write("Input: ");
            //int num = int.Parse(Console.ReadLine());
            //Console.WriteLine(num < 0 ? "Output: negative" : "Output: positive");
            #endregion

            #region 3- Write a program that takes 3 integers from the user then prints the max element and the min element

            //Console.Write("Input 3 integers (space or comma separated): ");
            //int[] numbers = Console.ReadLine()
            //    .Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries)
            //    .Select(int.Parse)
            //    .ToArray();

            //Console.WriteLine($"max element = {numbers.Max()}");
            //Console.WriteLine($"min element = {numbers.Min()}");
            #endregion

            #region 4- Write a program that allows the user to insert an integer number then check If a number is even or odd.

            //Console.Write("Input: ");
            //int num = int.Parse(Console.ReadLine());
            //Console.WriteLine(num % 2 == 0 ? "Even" : "Odd");
            #endregion

            #region 5- Write a program that takes character from the user then if it is a  vowel chars(a, e, I, o, u) then print(vowel) otherwise print(consonant). 

            //Console.Write("Input: ");
            //char ch = char.ToLower(Console.ReadKey().KeyChar);
            //Console.WriteLine();

            //if ("aeiou".Contains(ch))
            //    Console.WriteLine("Output: vowel");
            //else if (char.IsLetter(ch))
            //    Console.WriteLine("Output: consonant");
            #endregion

            #region 6- Write a program that allows the user to insert an integer then print   all numbers between 1 to that number.

            //Console.Write("Input: ");
            //int n = int.Parse(Console.ReadLine());
            //Console.WriteLine("Output: " + string.Join(", ", Enumerable.Range(1, n)));

            #endregion

            #region 7- Write a program that allows the user to insert an integer then     print a multiplication table up to 12.

            //Console.Write("Input: ");
            //int num = int.Parse(Console.ReadLine());
            //Console.Write("Outputs: ");
            //for (int i = 1; i <= 12; i++)
            //{
            //    Console.Write($"{num * i} ");
            //}
            //Console.WriteLine();
            #endregion

            #region 8- Write a program that allows to user to insert number then print all even numbers between 1 to this number
            //Console.Write("Input: ");
            //int limit = int.Parse(Console.ReadLine());
            //Console.Write("Output: ");
            //for (int i = 2; i <= limit; i += 2)
            //{
            //    Console.Write($"{i} ");
            //}
            //Console.WriteLine();

            #endregion

            #region 9- Write a program that takes two integers then prints the power. 
            //Console.Write("Input (base exponent): ");
            //string[] parts = Console.ReadLine().Split(' ');
            //int baseNum = int.Parse(parts[0]);
            //int exp = int.Parse(parts[1]);

            //long result = 1;
            //for (int i = 0; i < exp; i++)
            //{
            //    result *= baseNum;
            //}
            //Console.WriteLine($"Output: {result}");
            #endregion

            #region 10- Write a program to enter marks of five subjects and calculate total, average and percentage.

            //Console.Write("Enter Marks of five subjects: ");
            //int[] marks = Console.ReadLine().Split(' ').Select(int.Parse).ToArray();

            //int total = marks.Sum();
            //double average = marks.Average();
            //double percentage = (total / 500.0) * 100;

            //Console.WriteLine($"Total marks = {total}");
            //Console.WriteLine($"Average Marks = {(int)average}");
            //Console.WriteLine($"Percentage = {(int)percentage}");
            #endregion

            #region  11- Write a program to input the month number and print the number of days in that month.

            //Console.Write("Month Number: ");
            //int month = int.Parse(Console.ReadLine());
            //int days = month switch
            //{
            //    1 or 3 or 5 or 7 or 8 or 10 or 12 => 31,
            //    4 or 6 or 9 or 11 => 30,
            //    2 => 28, // or 29 for leap years
            //    _ => 0
            //};
            //Console.WriteLine($"Days in Month: {days}");
            #endregion

            #region   12- Write a program to create a Simple Calculator. 

            //Console.Write("Enter first number: ");
            //double a = double.Parse(Console.ReadLine());
            //Console.Write("Enter operator (+, -, *, /): ");
            //char op = Console.ReadKey().KeyChar;
            //Console.WriteLine();
            //Console.Write("Enter second number: ");
            //double b = double.Parse(Console.ReadLine());

            //double res = op switch
            //{
            //    '+' => a + b,
            //    '-' => a - b,
            //    '*' => a * b,
            //    '/' => b != 0 ? a / b : double.NaN,
            //    _ => double.NaN
            //};
            //Console.WriteLine($"Result: {res}");
            #endregion

            #region 13- Write a program to allow the user to enter a string and print the  REVERSE of it.

            //Console.Write("Input: ");
            //string input = Console.ReadLine();
            //char[] arr = input.ToCharArray();
            //Array.Reverse(arr);
            //Console.WriteLine("Reversed: " + new string(arr));
            #endregion

            #region   14 - Write a program to allow the user to enter int and print the REVERSED  of it.

            //Console.Write("Input: ");
            //int number = int.Parse(Console.ReadLine());
            //int reversed = 0;

            //while (number != 0)
            //{
            //    int remainder = number % 10;
            //    reversed = reversed * 10 + remainder;
            //    number /= 10;
            //}
            //Console.WriteLine($"Reversed: {reversed}");
            #endregion

            #region 15- Write a program in C# Sharp to find prime numbers within a range of  numbers.

            //Console.Write("Input starting number: ");
            //int start = int.Parse(Console.ReadLine());
            //Console.Write("Input ending number: ");
            //int end = int.Parse(Console.ReadLine());

            //Console.WriteLine($"The prime numbers between {start} and {end} are :");
            //for (int i = Math.Max(2, start); i <= end; i++)
            //{
            //    bool isPrime = true;
            //    for (int j = 2; j * j <= i; j++)
            //    {
            //        if (i % j == 0) { isPrime = false; break; }
            //    }
            //    if (isPrime) Console.Write($"{i} ");
            //}
            //Console.WriteLine();

            #endregion

            #region 16- Write a program in C# Sharp to convert a decimal number into binary  without using an array

            //Console.Write("Enter a number to convert: ");
            //int num = int.Parse(Console.ReadLine());
            //string binary = "";

            //int temp = num;
            //while (temp > 0)
            //{
            //    binary = (temp % 2) + binary;
            //    temp /= 2;
            //}
            //Console.WriteLine($"The Binary of {num} is {binary}.");
            #endregion

            #region 17- Create a program that asks the user to input three points (x1, y1), (x2, y2), and(x3, y3), and determines whether these points lie on single straight line.
            //Console.Write("Enter x1 y1: ");
            //var p1 = Console.ReadLine().Split().Select(double.Parse).ToArray();
            //Console.Write("Enter x2 y2: ");
            //var p2 = Console.ReadLine().Split().Select(double.Parse).ToArray();
            //Console.Write("Enter x3 y3: ");
            //var p3 = Console.ReadLine().Split().Select(double.Parse).ToArray();

           
            //bool isCollinear = (p2[1] - p1[1]) * (p3[0] - p2[0]) == (p3[1] - p2[1]) * (p2[0] - p1[0]);
            //Console.WriteLine(isCollinear ? "Points lie on a straight line." : "Points do not lie on a straight line.");

            #endregion







        }
    }
}