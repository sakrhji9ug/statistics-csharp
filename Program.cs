using System;
using System.Linq;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        double[] data = {
            115, 182, 191, 31, 196, 1099, 5, 172, 10, 179, 83, 21, 20, 21,
            186, 177, 195, 193, 188, 199, 62, 109, 105, 183, 110
        };

        int n = data.Length;

        // Mean
        double mean = data.Average();

        // Mode
        var mode = data.GroupBy(x => x)
                       .OrderByDescending(g => g.Count())
                       .First().Key;

        // Sort for median & quartiles
        var sorted = data.OrderBy(x => x).ToArray();

        // Median
        double median = GetPercentile(sorted, 50);

        // Variance
        double variance = data.Sum(x => Math.Pow(x - mean, 2)) / n;

        // Standard Deviation
        double stdDev = Math.Sqrt(variance);

        // Percentiles
        double p20 = GetPercentile(sorted, 20);
        double p50 = GetPercentile(sorted, 50);

        // Quartiles
        double q1 = GetPercentile(sorted, 25);
        double q2 = GetPercentile(sorted, 50);
        double q3 = GetPercentile(sorted, 75);

        // Range
        double range = sorted.Max() - sorted.Min();

        // Interquartile Range
        double iqr = q3 - q1;

        // Summation of deviations (Xi - mean)
        double sumDeviations = data.Sum(x => x - mean);

        // Output
        Console.WriteLine($"Mean = {mean}");
        Console.WriteLine($"Mode = {mode}");
        Console.WriteLine($"Median = {median}");
        Console.WriteLine($"Variance = {variance}");
        Console.WriteLine($"P20 = {p20}");
        Console.WriteLine($"P50 = {p50}");
        Console.WriteLine($"Q1 = {q1}");
        Console.WriteLine($"Q2 = {q2}");
        Console.WriteLine($"Q3 = {q3}");
        Console.WriteLine($"Range = {range}");
        Console.WriteLine($"IQR = {iqr}");
        Console.WriteLine($"Standard Deviation = {stdDev}");
        Console.WriteLine($"Summation of Deviations = {sumDeviations}");
    }

    static double GetPercentile(double[] sortedData, double percentile)
    {
        double position = (percentile / 100.0) * (sortedData.Length - 1);
        int lower = (int)Math.Floor(position);
        int upper = (int)Math.Ceiling(position);

        if (lower == upper)
            return sortedData[lower];

        return sortedData[lower] + (position - lower) * (sortedData[upper] - sortedData[lower]);
    }
}
