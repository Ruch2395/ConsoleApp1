using System.Collections;
using System.Net;
using System.Reflection;
using System.Text.Json;


public class Program
{
    public static void Main(string[] args)
    {
        Dictionary<char, int> dictionary = new Dictionary<char, int>()
        {
            {'a', 1},
            {'b', 3},
            {'c', 3},
            {'d', 2},
            {'e', 1},
            {'f', 4},
            {'g', 2},
            {'h', 4},
            {'i', 1},
            {'j', 8},
            {'k', 5},
            {'l', 1},
            {'m', 3},
            {'n', 1},
            {'o', 1},
            {'p', 3},
            {'q', 10},
            {'r', 1},
            {'s', 1},
            {'t', 1},
            {'u', 1},
            {'v', 4},
            {'w', 4},
            {'x', 8},
            {'y', 4},
            {'z', 10}
        };
        string path = @"C:\Users\GJ311DA\OneDrive - EY\Desktop\dictionary.json";
        string json = File.ReadAllText(path);
        string[] words = JsonSerializer.Deserialize<string[]>(json);

        var result = GetTopScrabledWords.GetTopWords(words, dictionary);

        string output = string.Join(" ", result.Keys);
        Console.WriteLine(output);
        Console.WriteLine("Please enter the threshold value");
        var t = Console.Read();
        Console.WriteLine("Please enter the list of response times for your microservices endpoints");
        var s = Console.Read();

        var calculateAverage = new CalculateAverage();
        List<int> responseTimes = new List<int>()
        {
            1,
            5,
            7,
            12,
            6,
            8,
            45,
            3
        };
        var threshHold = 10;
        var response = calculateAverage.CalculateAverageResponseTimeBelowThreshold(responseTimes, threshHold);
        Console.WriteLine(response.ToString());
    }

}

public static class GetTopScrabledWords
{

    public static Dictionary<string,int> GetTopWords(string[] words, Dictionary<char,int> dictionary)  
    {
        Dictionary<string, int> result = new Dictionary<string, int>();
        int count = 0;
        foreach (string word in words)
        {
            foreach (char c in word)
            {
                if (dictionary.ContainsKey(c))
                {
                    count = count + dictionary[c];
                }
            }
            result.Add(word, count);
        }
        //Order by descending oder values in Dictionary
        return result
             .OrderByDescending(x => x.Value)
             .ThenBy(x => x.Key)
             .Take(3)
             .ToDictionary(x => x.Key, x => x.Value);

    }
}

public class CalculateAverage
{
    public double CalculateAverageResponseTimeBelowThreshold(List<int> responseTimes, int threshold)
    {
        responseTimes = responseTimes.FindAll(x => x < threshold);
        return responseTimes.Average();
    }
}




