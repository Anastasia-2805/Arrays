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
            // Середнє арифметичне масиву
            int[] numbers = { 1, 2, 3, 4, 5,6 };
            double average = numbers.Average();
            Console.WriteLine("Середнє арифметичне масиву: " + average);
            //Чи є масив паліндромом
            int[] palindromeArray = { 1, 2, 3, 2, 1 };
            bool isPalindrome = palindromeArray.SequenceEqual(palindromeArray.Reverse());
            Console.WriteLine("Масив є паліндромом: " + isPalindrome);
            //Парні числа з масиву
            int[] evenNumbers = numbers.Where(m => m % 2 == 0).ToArray();
            Console.WriteLine("Парні числа з масиву: " + string.Join(", ", evenNumbers));
            //Сума додатніх чисел масиву
            int sumOfPositive = numbers.Where(m => m > 0).Sum();
            Console.WriteLine("Сума додатніх чисел масиву: " + sumOfPositive);
            //Найменший індекс масиву
            int minIndex = Array.IndexOf(numbers, numbers.Min());
            Console.WriteLine("Найменший індекс масиву: " + minIndex);
            //Добуток від’ємних чисел масиву
            int productOfNegative = numbers.Where(m => m < 0).Aggregate(1, (acc, m) => acc * m);
            Console.WriteLine("Добуток від’ємних чисел масиву: " + productOfNegative);


            //Багатовимірні масиви
            //Сума елементів головної діагоналі
            int[,] matrix = { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };
            int sumMainDiagonal = 0;
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                sumMainDiagonal += matrix[i, i];
            }
            Console.WriteLine("Сума елементів головної діагоналі: " + sumMainDiagonal);
            //Добуток елементів заданої діагоналі
            int diagonalIndex = 1; 
            int productDiagonal = 1;
            for (int i = 0; i < matrix.GetLength(0) - diagonalIndex; i++)
            {
                productDiagonal *= matrix[i, i + diagonalIndex];
            }
            Console.WriteLine("Добуток елементів заданої діагоналі: " + productDiagonal);
            //Обертання матриці на 90 градусів проти годинниковою стрілкою
            int n = matrix.GetLength(0);
            int[,] rotatedMatrix = new int[n, n];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    rotatedMatrix[n - j - 1, i] = matrix[i, j];
                }
            }
            Console.WriteLine("Обертання матриці на 90 градусів проти годинниковою стрілкою:");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write(rotatedMatrix[i, j] + " ");
                }
                Console.WriteLine();

            }
        }
}
}
