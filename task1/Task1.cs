public static class Task1
{
    public static List<int> WaysHandler(int n, int m)
    {
        var array = new int[n];
        for (int i = 0; i < n; i++)
        {
            array[i] = i + 1;
        }
        var result = new List<int>() { array[0] };
        var index = m - 1;
        while (true)
        {
            if (index >= n)
                index -= n;

            if (index == 0) break;

            result.Add(array[index]);
            index += m - 1;
        }
        return result;
    }

    public static void Write(List<int> list)
    {
        foreach (var item in list)
        {
            Console.Write(item);
        }
    }
    public static void Main(string[] args)
    {
        if (args.Length != 4)
        {
            return;
        }

        var result1 = Task.Run(() => WaysHandler(int.Parse(args[0]), int.Parse(args[1])));
        var result2 = Task.Run(() => WaysHandler(int.Parse(args[2]), int.Parse(args[3])));

        Task.WaitAll(result1, result2);

        Write(result1.Result);
        Write(result2.Result);
    }
}