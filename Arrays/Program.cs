using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arrays
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Lab.Task1();
            Lab.Task2();
            Lab.Task3();
            Lab.Task4();
            Lab.Task5();
            Lab.Task6();
            Lab.Task7();
            Lab.Task8();
            Lab.Task9();

        }
        class Lab
        {
            public static void Task1()
            {
                int[] arr = { 12, 45, 23, 67, 34, 89, 15, 56, 78, 41 };

                Console.WriteLine("Масив чисел:");
                Console.WriteLine($"Масив: [{string.Join(", ", arr)}]");
                if (arr.Length == 0)
                {
                    Console.WriteLine("Масив порожній");
                    return;
                }
                int sum = 0;
                for (int i = 0; i < arr.Length; i++)
                {
                    sum += arr[i];
                }

                int count = arr.Length;

                double average = (double)sum / count;
                Console.WriteLine($"Середнє арифметичне: {average}");
            }
            public static void Task2()
            {
                int[] array1 = { 1, 2, 3, 2, 1 };
                int[] array2 = { 1, 2, 3, 4, 5 };
                CheckPalindrome(array1);
                CheckPalindrome(array2);
            }
            public static bool IsPalindrome(int[] arr)
            {
                if (arr.Length <= 1)
                {
                    return true;
                }
                int left = 0;
                int right = arr.Length - 1;
                while (left < right)
                {
                    if (arr[left] != arr[right])
                    {
                        return false;
                    }
                    left++;
                    right--;
                }
                return true;
            }
            public static void CheckPalindrome(int[] arr)
            {
                Console.WriteLine($"Масив: [{string.Join(", ", arr)}]");

                bool isPalindrome = IsPalindrome(arr);

                if (isPalindrome)
                {
                    Console.WriteLine("Це Паліндром");
                }
                else
                {
                    Console.WriteLine("Це не паліндром");
                }
            }
            public static void Task3()
            {
                int[] numbers = { 12, 7, 18, 5, 24, 9, 30, 11, 16, 3 };
                Console.WriteLine("Масив чисел:");
                Console.WriteLine(string.Join(", ", numbers));
                Console.WriteLine("Парні числа в масиві:");
                for (int i = 0; i < numbers.Length; i++)
                {
                    if (numbers[i] % 2 == 0)
                    {
                        Console.WriteLine(numbers[i]);
                    }
                }
                Console.WriteLine();
            }
            public static void Task4()
            {
                int[] numbers = { 10, -5, 8, -3, 15, 0, -7, 20, 12, -1 };
                Console.WriteLine("Масив чисел:");
                Console.WriteLine(string.Join(", ", numbers));
                int sum = 0;
                for (int i = 0; i < numbers.Length; i++)
                {
                    if (numbers[i] > 0)
                    {
                        Console.WriteLine($"Додатне число: {numbers[i]}");
                        sum += numbers[i];
                    }
                }
                Console.WriteLine($"Сума: {sum}");
            }
            public static void Task5()
            {
                int[] numbers = { 10, 25, 18, 25, 30, 18, 25, 40 };
                int findElement = 25;
                Console.WriteLine("Масив чисел:");
                for (int i = 0; i < numbers.Length; i++)
                {
                    Console.WriteLine($"Індекс {i}: {numbers[i]}");
                }

                Console.WriteLine($"Шукаємо елемент: {findElement}");
                int foundIndex = -1;
                for (int i = 0; i < numbers.Length; i++)
                {
                    if (numbers[i] == findElement)
                    {
                        foundIndex = i;
                        break;
                    }
                }
                if (foundIndex != -1)
                {
                    Console.WriteLine($" {findElement}");
                    Console.WriteLine($"Найменший індекс: {foundIndex}");
                }
                else
                {
                    Console.WriteLine(" Елемент не знайдено");
                }
            }
            public static void Task6()
            {
                int[] numbers = { 10, -5, 8, -3, 15, 0, -7, 20, 12, -1 };
                Console.WriteLine("Масив чисел:");
                Console.WriteLine(string.Join(", ", numbers));
                int mul = 1;
                for (int i = 0; i < numbers.Length; i++)
                {
                    if (numbers[i] < 0)
                    {
                        Console.WriteLine($"Від'ємне число: {numbers[i]}");
                        mul *= numbers[i];
                    }
                }
                Console.WriteLine($"Добуток: {mul}");


            }
            public static void Task7()
            {
                {
                    int[,] matrix = {
                    { 1, 2, 3, 4 },
                    { 5, 6, 7, 8 },
                    { 9, 10, 11, 12 },
                    { 13, 14, 15, 16 }
                };
                    int sum = 0;
                    int rows = matrix.GetLength(0);
                    int cols = matrix.GetLength(1);
                    int minSize = Math.Min(rows, cols);
                    for (int i = 0; i < minSize; i++)
                    {
                        sum += matrix[i, i];
                        Console.WriteLine($"Елемент [{i},{i}] = {matrix[i, i]}");
                    }

                    Console.WriteLine($"Сума елементів головної діагоналі: {sum}");
                }
            }
            public static void Task8()
            {
                int[,] matrix = {
                    { 4, 2, 3 },
                    { 1, 5, 6 },
                    { 7, 8, 9 }
                };
                int column = 2;
                long mul = 1;
                int rows = matrix.GetLength(0);

                for (int i = 0; i < rows; i++)
                {
                    mul *= matrix[i, column];
                }

                Console.WriteLine($"Добуток елементів 2 стовпця:{mul}");
            }
            public static void Task9() {
                int[,] matrix = {
                    { 1, 2, 3 },
                    { 4, 5, 6 },
                    { 7, 8, 9 }
                 };

                int n = matrix.GetLength(0);
                int[,] rotated = new int[n, n];

                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        rotated[n - 1 - j, i] = matrix[i, j];
                    }
                }
                Console.WriteLine("Обернута матриця:");
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        Console.Write($"{rotated[i, j],4}");
                    }
                    Console.WriteLine();
                }
            }
        } 
    }
}




