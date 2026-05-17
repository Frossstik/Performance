using System.Text.Json;
using task3;

public class Task3
{
    public static void FillValues(Test test, Dictionary<int, string> valuesDict)
    {
        if (valuesDict.ContainsKey(test.Id))
        {
            test.Value = valuesDict[test.Id];
        }

        if (test.Values != null)
        {
            foreach (var child in test.Values)
            {
                FillValues(child, valuesDict);
            }
        }
    }

    public static void Main(string[] args)
    {
        if (args.Length != 3)
        {
            return;
        }

        string testsPath = args[0];
        string valuesPath = args[1];
        string reportPath = args[2];

        var testsJson = File.ReadAllText(testsPath);
        var valuesJson = File.ReadAllText(valuesPath);

        var tests = JsonSerializer.Deserialize<TestsRoot>(testsJson);
        var values = JsonSerializer.Deserialize<ValuesRoot>(valuesJson);

        var valuesDict = values.Values.ToDictionary(v => v.Id, v => v.Value);

        foreach (var test in tests.Tests)
        {
            FillValues(test, valuesDict);
        }

        var options = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        string reportJson = JsonSerializer.Serialize(tests, options);

        File.WriteAllText(reportPath, reportJson);

        Console.WriteLine("report.json успешно создан");
    }
}