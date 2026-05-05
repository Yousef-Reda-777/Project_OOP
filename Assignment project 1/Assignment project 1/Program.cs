using System;
using System.Collections.Generic;
using System.Linq;

class Statistics
{
    private List<int> data;

    public Statistics(List<int> numbers)
    {
        data = numbers;
        data.Sort();
    }

    public double Mean() => data.Average();

    public double Median()
    {
        int n = data.Count;
        if (n % 2 == 0)
            return (data[n / 2] + data[n / 2 - 1]) / 2.0;
        return data[n / 2];
    }

    public int Mode()
    {
        return data.GroupBy(x => x)
                   .OrderByDescending(g => g.Count())
                   .First().Key;
    }

    public double Variance()
    {
        double mean = Mean();
        return data.Average(x => Math.Pow(x - mean, 2));
    }

    public double StdDev() => Math.Sqrt(Variance());

    public double Percentile(double p)
    {
        int index = (int)((p / 100.0) * (data.Count - 1));
        return data[index];
    }

    public double Q1() => Percentile(25);
    public double Q2() => Median();
    public double Q3() => Percentile(75);

    public int Range() => data.Max() - data.Min();

    public double IQR() => Q3() - Q1();

    public double SumOfSquares()
    {
        double mean = Mean();
        return data.Sum(x => Math.Pow(x - mean, 2));
    }
}

class Program
{
    static void Main()
    {
        List<int> numbers = new List<int>()
        {
            115,182,191,31,196,1099,5,172,10,179,83,21,20,21,
            186,177,195,193,188,199,62,109,105,183,110
        };

        Statistics s = new Statistics(numbers);

        Console.WriteLine("Mean = " + s.Mean());
        Console.WriteLine("Mode = " + s.Mode());
        Console.WriteLine("Median = " + s.Median());
        Console.WriteLine("Variance = " + s.Variance());
        Console.WriteLine("P20 = " + s.Percentile(20));
        Console.WriteLine("P50 = " + s.Percentile(50));
        Console.WriteLine("Q1 = " + s.Q1());
        Console.WriteLine("Q2 = " + s.Q2());
        Console.WriteLine("Q3 = " + s.Q3());
        Console.WriteLine("Range = " + s.Range());
        Console.WriteLine("IQR = " + s.IQR());
        Console.WriteLine("Std Dev = " + s.StdDev());
        Console.WriteLine("Sum of Squares = " + s.SumOfSquares());
    }
}