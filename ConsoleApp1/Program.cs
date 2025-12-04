namespace ConsoleApp1
{
    using System;

    class HelloWorld
    {
        static void Main()
        {
            Console.WriteLine("please Enter the number items: ");
            int size = int.Parse(Console.ReadLine());
            int[] numbers = new int[size];  
            for (int i = 0; i < size; i++)
            {
                Console.WriteLine($"Enter item number{i + 1}: ");
                numbers[i] = int.Parse(Console.ReadLine());
            }
            int sum = 0 , smallestNumber = int.MaxValue , greatestNumber = 0;
            foreach(int number in numbers)
            {
                sum += number;
                if (number < smallestNumber)
                {
                    smallestNumber = number;
                }
                if(number > greatestNumber)
                {
                    greatestNumber = number;
                }
            }
            double avrage = sum / size;
            Console.WriteLine($"smallestNumber is:{smallestNumber}");
            Console.WriteLine($"greatestNumber is:{greatestNumber}");
            Console.WriteLine($"avrage is:{avrage}");
            
            

        }
    }
}
