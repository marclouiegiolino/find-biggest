// using System;

// namespace FindBiggest
// {
//     class Program
//     {
//         static int FindBiggest(int[] arr, int start, int end)
//         {
//             if (start == end)
//                 return arr[start];

//             int mid = (start + end) / 2;

//             int leftBiggest = FindBiggest(arr, start, mid);
//             int rightBiggest = FindBiggest(arr, mid + 1, end);

//             return Math.Max(leftBiggest, rightBiggest);
//         }

//         static void Main(string[] args)
//         {
//             Console.WriteLine("Enter numbers separated by spaces:");
//             string input = Console.ReadLine();

//             int[] numbers = Array.ConvertAll(input.Split(' '), int.Parse);

//             int biggest = FindBiggest(numbers, 0, numbers.Length - 1);

//             Console.WriteLine("Original: " + string.Join(" ", numbers));

//             Console.WriteLine($"The biggest number is: {biggest}");

//         }
//     }
// }