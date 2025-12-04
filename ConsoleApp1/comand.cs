using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    class comand
    {
        //bool isAlive = false;
        //Console.WriteLine("is isAlive: " + isAlive);
        //isAlive = true;
        //Console.WriteLine("is isAlive: " + isAlive);

        //bool boolean1 = false, boolean2 = false;
        //bool result1 = boolean1 & boolean2;
        //bool result2 = boolean1 && boolean2;
        //Console.WriteLine("Result of & : " + result1);
        //Console.WriteLine("Result of && : " + result2);

        //Console.WriteLine("***********befor change boolean1 is true************");
        //boolean2 = true;
        //bool result3 = boolean1 & boolean2;
        //bool result4 = boolean1 && boolean2;
        //Console.WriteLine("Result of & : " + result3);
        //Console.WriteLine("Result of && : " + result4);

        //Console.WriteLine("bool OR");
        //bool boolean1 = false, boolean2 = false;
        //bool result1 = boolean1 | boolean2;
        //bool result2 = boolean1 || boolean2;
        //Console.WriteLine("Result of | : " + result1);
        //Console.WriteLine("Result of || : " + result2);

        //Console.WriteLine("***********befor change boolean1 is true************");
        //boolean2 = true;
        //bool result3 = boolean1 | boolean2;
        //bool result4 = boolean1 || boolean2;
        //Console.WriteLine("Result of | : " + result3);
        //Console.WriteLine("Result of || : " + result4);

        //Console.WriteLine("***************bool NOT***************");
        //bool boolean1 = false, boolean2 = false;
        //bool result1 = !boolean1;
        //Console.WriteLine("Result of !boolean1 : " + result1);
        //bool result2 = !boolean2;
        //Console.WriteLine("Result of !boolean2 : " + result2);

        //Console.WriteLine("*****XOR**********");
        //bool boolean1 = true, boolean2 = true;     
        //bool result1 = boolean1 ^ boolean2;
        //Console.WriteLine("Result of ^ : " + result1);

        //Console.WriteLine("****char*****");
        //char c1 = 'A';
        //Console.WriteLine(c1);
        //Console.WriteLine((int)c1);
        //bool isdigit = char.IsDigit('A');
        //Console.WriteLine(isdigit);
        //isdigit = char.IsDigit('1');
        //Console.WriteLine(isdigit);
        //bool isdigit = char.IsLetter('A');
        //Console.WriteLine(isdigit);
        //isdigit = char.IsLetter('1');
        //Console.WriteLine(isdigit);

        //Console.WriteLine("**********ASCII_APP***********");
        //for(char c= 'a'; c <= 'z'; c++ )
        //{
        //    int ASCII = (int)c;
        //    Console.WriteLine(ASCII);
        //}
        //Console.WriteLine("exit");
        //Console.ReadKey();

        //Console.WriteLine("********string***********");
        //Console.WriteLine("hello \\t\\t world");
        //string x = " hallo ";
        //string y = "mohamed ";
        //Console.WriteLine(x + y);
        //        string c = @"hi im mohamed ahmed ali amer
        //im learing cs
        //age = 20
        //level 3 
        //id:2301241
        //";
        //        Console.WriteLine(c);
        //        string name = "mohamed";
        //        Console.WriteLine("hallo " + name +"\nwelcom to c# course");


        //string name = "";
        //Console.Write("please enter your name: ");
        //name = Console.ReadLine();
        //Console.WriteLine($"welcom ***{ name }*** ");
        //Console.WriteLine($"length {name.Length}");
        //Console.WriteLine($"upper {name.ToUpper()}");
        //Console.WriteLine($"lower {name.ToLower()}"); 
        //Console.WriteLine(name.StartsWith("A",StringComparison.OrdinalIgnoreCase));
        //Console.WriteLine(name.StartsWith("a"));
        //Console.WriteLine(name.EndsWith("ED",StringComparison.OrdinalIgnoreCase));
        //Console.WriteLine(name.EndsWith("ed"));
        //Console.WriteLine("هل بيحتوي علي الحروف دي ول لا");
        //Console.WriteLine(name.Contains("amx"));
        //Console.WriteLine(name.Contains("edx"));
        //Console.WriteLine("index");
        //Console.WriteLine(name.IndexOf("o"));
        //Console.WriteLine(name.IndexOf("MO",StringComparison.OrdinalIgnoreCase));
        //Console.WriteLine(name.Replace("amer", "mohamed" , StringComparison.OrdinalIgnoreCase));

        //(ex1)
        //string name = "";
        //Console.WriteLine("please enter your name");
        //name = Console.ReadLine();

        //string name1 = "";
        //Console.WriteLine("please enter your name");
        //name1 = Console.ReadLine();

        //string name2 = "";
        //Console.WriteLine("please enter your name");
        //name2 = Console.ReadLine();

        //Console.WriteLine($"welcom {name} ");
        //Console.WriteLine(name1);
        //Console.WriteLine(name2);

        //Console.WriteLine("*******data tyepes************");

        //Console.WriteLine($"long memory size: {sizeof(long)}");
        //Console.WriteLine($"ulong memory size: {sizeof(ulong)}");
        //Console.WriteLine("_______________________________");
        //Console.WriteLine($"long min value: {long.MinValue}");
        //Console.WriteLine($"ulong min value: {ulong.MinValue}");
        //Console.WriteLine("_______________________________");
        //Console.WriteLine($"ulong max value: {long.MaxValue}");
        //Console.WriteLine($"ulong max value: {ulong.MaxValue}");

        //float f = 5.543242342244f;
        //double d = 5.543242342244;
        //Console.WriteLine($"float: {f}");
        //Console.WriteLine($"double: {d}");
        //Console.WriteLine($"float memory size: {sizeof(float)}");
        //Console.WriteLine($"double memory size: {sizeof(double)}");
        //Console.WriteLine("_______________________________");
        //Console.WriteLine($"float min value: {float.MinValue}");
        //Console.WriteLine($"double min value: {double.MinValue}");
        //Console.WriteLine("_______________________________");
        //Console.WriteLine($"float max value: {float.MaxValue}");
        //Console.WriteLine($"double max value: {double.MaxValue}");
        //int x = 10;
        //int y = 20;
        //int c = -10;
        //Console.WriteLine(x + y);

        //uint x1 = 10;
        //uint y1 = 20;
        //uint c1 = -10; Not allawed

        //Console.WriteLine("*********Arithmetic Operators**************");

        //int x = 10;
        //int y = 25;
        //var z = y / x;
        //Console.WriteLine($"{x} + {y} = {x + y}");
        //Console.WriteLine($"{x} - {y} = {x - y}");
        //Console.WriteLine($"{x} * {y} = {x * y}");
        //Console.WriteLine($"{y} / {x} = {y / x}");
        //Console.WriteLine($"{y} % {x} = {y % x}");
        //Console.WriteLine(x++); //10
        //Console.WriteLine(y++); // 25
        //Console.WriteLine("---------------------------------");
        //Console.WriteLine(++x); // 12
        //Console.WriteLine(++y); // 27
        //Console.WriteLine("---------------------------------");
        //Console.WriteLine(--x); // 11
        //Console.WriteLine(--y); // 26
        //Console.WriteLine("---------------------------------");
        //Console.WriteLine(x--); // 11
        //Console.WriteLine(y--); // 26

        //Console.WriteLine("*************Comparison Operators****************");
        //double x = 5;
        //Console.WriteLine($"x == 5 ? {x == 5} "); // true
        //Console.WriteLine($"x == 10 ? {x == 10} "); // false

        //Console.WriteLine("------------------------------------------");

        //Console.WriteLine($"x != 5 ? {x != 5} "); // false
        //Console.WriteLine($"x != 10 ? {x != 10} "); // true


        //Console.WriteLine("Enter your B_D: ");
        //string year = Console.ReadLine();
        //int day = int.Parse(year);
        //Console.WriteLine($"your age untel 2026 = {2026 - day}");

        //Console.WriteLine("*****************App even or ood*******************");
        //Console.WriteLine("Enter a number: ");
        //string number = Console.ReadLine();
        //int parsedNumber = int.Parse(number);

        //if (parsedNumber == 0)
        //{
        //    Console.WriteLine("The number = 0");
        //}
        //else if (parsedNumber % 2 == 0)
        //{
        //    Console.WriteLine("The number is even");
        //}
        //else
        //{
        //    Console.WriteLine("The number is not even");
        //}

        //Console.WriteLine("**********Array***********");
        //              0 1 2 3 4 5 6
        //int[] videos = {1,4,3,2,5,7,6};
        //int[] videos2 = new int[7];
        //videos[2] = 10;
        //Array.Copy(videos, videos2 ,videos.Length);
        //Console.WriteLine(videos2[2]);
        //Console.WriteLine(videos[5]);
        //Array.Sort(videos);
        //Console.WriteLine(videos[5]);


        //Console.WriteLine("**********for loops***********");

        //Console.WriteLine("*****************App1**************");
        //int sum = 0;
        //float average = 0;

        //Console.WriteLine("Enter the size of array: ");
        //int size = int.Parse(Console.ReadLine());

        //int[] arr = new int[size];

        //// إدخال عناصر المصفوفة
        //for (int i = 0; i < size; i++)
        //{
        //    Console.Write($"Enter Array item number {i + 1}: ");
        //    arr[i] = int.Parse(Console.ReadLine());
        //}

        //// جمع عناصر المصفوفة
        //foreach (int number in arr)
        //{
        //    sum += number;
        //}
        //Console.WriteLine($"Sum = {sum}");

        //// حساب المتوسط
        //average = (float)sum / size;

        //Console.WriteLine($"Average = {average}");

        //Console.WriteLine("*****************App2****************");
        //Console.WriteLine("Enter size Array of aitems : ");
        //int size = int.Parse(Console.ReadLine());
        //int[] arr = new int[size];
        //for (int i = 0; i < size; i++)
        //{
        //    Console.Write($"Enter array item number {i + 1} : ");
        //    arr[i] = int.Parse(Console.ReadLine());
        //}
        //int[] revrsed = new int[size];
        //for (int i = size - 1; i >= 0; i--)
        //{
        //    revrsed[size - i - 1] = arr[i];
        //}
        //foreach (int number in arr)
        //{
        //    Console.WriteLine(number);
        //}
        //Console.WriteLine("_______________________");
        //foreach(int number in revrsed)
        //{
        //    Console.WriteLine(number);
        //}



        //char[] arr = { '1', '2', '3', '4', '5' };
        //foreach (char digit in arr)
        //{
        //    Console.WriteLine($"{digit} = {(int)digit}");
        //}

        //for (int i = 0; i < arr.Length; i++)
        //{
        //    Console.WriteLine($"{arr[i]} = {(int)arr[i]}"); 
        //}

        //for (int i = 0; i < 9; i++)
        //{
        //    if (i % 2 == 0)
        //    {
        //        Console.WriteLine($"{i} is Even");
        //    }
        //    else
        //    {
        //        Console.WriteLine($"{i} is Odd");
        //    }
        //}

        //int[] num = new int[5];

        //for (int i = 0; i < 5; i++)
        //{
        //    Console.Write($"Enter the number {i}: ");
        //    num[i] = int.Parse(Console.ReadLine());
        //}

        //// إنشاء مصفوفة جديدة بـ 5 عناصر فقط
        //int[] arr = new int[5];

        //// نسخ أول 5 عناصر من num إلى arr
        //Array.Copy(num, arr, 5);

        //// ترتيب المصفوفة
        //Array.Sort(arr);

        //// طباعة عناصر المصفوفة
        //Console.WriteLine("Sorted array:");
        //foreach (int n in arr)
        //{
        //    Console.WriteLine(n);
        //}


        //int[] x = { 10, 20, 30, 40, 50 };
        //for (int i = 0; i < x.Length; i+=2) 
        //{
        //    Console.WriteLine(x[i]);    // 10 30 50
        //}

        //int[] x = { 10, 20, 30, 40, 50 };
        //for (int i = 0; i < x.Length; i++)
        //{
        //    Console.WriteLine(x[i]); // 10 20 30 40 50
        //}

        //int x = 5;
        //for(int i = 0; i<10; i++)
        //{
        //    Console.WriteLine($"x + i = { x + i}");
        //}


        //Console.WriteLine("*****************Do & while loop ******************");

        //while (true)
        //{
        //    Console.WriteLine("Enter your name: ");
        //    string c = Console.ReadLine();
        //    Console.WriteLine("please select an option: ");
        //    Console.WriteLine("1. Convert an capital ");
        //    Console.WriteLine("2. Convert an lower ");
        //    Console.WriteLine("3. print string length ");
        //    string selectedOption = Console.ReadLine();
        //    switch(selectedOption)
        //    {
        //        case "1": Console.WriteLine(c.ToUpper());
        //            break;
        //        case "2":Console.WriteLine(c.ToLower());
        //            break;
        //        case "3":Console.WriteLine(c.Length);
        //            break;
        //        default:Console.WriteLine("Invalid Option !");
        //           break;
        //    }

        //if (selectedOption == "1")  
        //{
        //    Console.WriteLine(c.ToUpper());
        //}
        //else if (selectedOption == "2")
        //{
        //    Console.WriteLine(c.ToLower());
        //}
        //else if (selectedOption == "3")
        //{
        //    Console.WriteLine(c.Length);
        //}
        //else
        //{
        //    Console.WriteLine("Invalid Option !");
        //}
    }



    //while (true)
    //{
    //    Console.WriteLine("Enter the user name: ");
    //    string user_name = Console.ReadLine();

    //    Console.WriteLine("Enter the password: ");
    //    string password = Console.ReadLine();

    //    Console.WriteLine("Enter login (or type 'exit' to quit): ");
    //    string text = Console.ReadLine();

    //    if (text.ToLower() != "exit")
    //    {
    //        Console.WriteLine(text.ToUpper());
    //    }
    //    else
    //    {
    //        break;
    //    }
    //}


    //int x = 11;
    //while (x <= 10)
    //{
    //    Console.WriteLine(x++);
    //}

    //do
    //{
    //    Console.WriteLine(x++);
    //}
    //while (x <= 10);

    //Console.WriteLine("*******methods**********");

        //    int[] arr = { 1, 2, 3, 45, 6, 7, 8 };
        //    avrage(arr);

        //    arr = new int[] { 10, 20, 30, 40, 60, 70, 80 };
        //    avrage(arr , true);
        //}

        //static double avrage(int[] numbers , bool printToConsole = false)
        //{
        //    int sum = 0;

        //    foreach (int number in numbers)
        //    {
        //        sum += number;
        //    }

        //    double average = (double)sum / numbers.Length;
        //    if (printToConsole == true)
        //    {
        //        Console.WriteLine($"Average = {average}");
        //    }
            
        //    return average;
}

