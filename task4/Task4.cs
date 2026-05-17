using System;
using System.IO;
using System.Linq;

public static class Task4
{
    public static void Main(string[] args)
    {
        if (args.Length != 1)
        {
            return;
        }

        string path = args[0];

        int[] nums = File.ReadAllLines(path)
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(int.Parse)
            .ToArray();

        Array.Sort(nums);

        int median = nums[nums.Length / 2];

        int moves = 0;

        foreach (int num in nums)
        {
            moves += Math.Abs(num - median);
        }

        if (moves > 20)
        {
            Console.WriteLine("20 ходов недостаточно для приведения всех элементов массива к одному числу");
        }
        else
        {
            Console.WriteLine(moves);
        }
    }
}