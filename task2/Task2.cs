using System.Globalization;

public static class Task2
{
    public static int IsInEllipse(double a, double b, double x, double y, double x0, double y0)
    {
        double result =
            ((x - x0) * (x - x0)) / (a * a) +
            ((y - y0) * (y - y0)) / (b * b);

        const double eps = 1e-9;

        if (Math.Abs(result - 1) < eps)
            return 0;
        else if (result < 1)
            return 1;
        else
            return 2;
    }
    public static void Main(string[] args)
    {
        if (args.Length != 2)
        {
            return;
        }

        string ellipseFile = args[0];
        string pointsFile = args[1];

        var ellipseLines = File.ReadAllLines(ellipseFile);

        var center = ellipseLines[0]
            .Split(' ', StringSplitOptions.RemoveEmptyEntries);

        var radius = ellipseLines[1]
            .Split(' ', StringSplitOptions.RemoveEmptyEntries);

        double x0 = double.Parse(center[0], CultureInfo.InvariantCulture);
        double y0 = double.Parse(center[1], CultureInfo.InvariantCulture);

        double a = double.Parse(radius[0], CultureInfo.InvariantCulture);
        double b = double.Parse(radius[1], CultureInfo.InvariantCulture);

        var points = File.ReadAllLines(pointsFile);

        foreach (var point in points)
        {
            var coords = point
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);

            double x = double.Parse(coords[0], CultureInfo.InvariantCulture);
            double y = double.Parse(coords[1], CultureInfo.InvariantCulture);

            Console.WriteLine(IsInEllipse(a, b, x, y, x0, y0));
        }
    }
}