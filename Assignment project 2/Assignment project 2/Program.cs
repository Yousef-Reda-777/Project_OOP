using System;
using System.Collections.Generic;
using System.Linq;

class OutlierChecker
{
    private List<int> data;

    public OutlierChecker(List<int> numbers)
    {
        data = numbers;
        data.Sort();
    }

    double Percentile(double p)
    {
        int index = (int)((p / 100.0) * (data.Count - 1));
        return data[index];
    }

    public void CheckOutliers()
    {
        double q1 = Percentile(25);
        double q3 = Percentile(75);
        double iqr = q3 - q1;

        double lower = q1 - 1.5 * iqr;
        double upper = q3 + 1.5 * iqr;

        Console.WriteLine("Outliers:");

        foreach (var num in data)
        {
            if (num < lower || num > upper)
                Console.WriteLine(num);
        }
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

        OutlierChecker o = new OutlierChecker(numbers);
        o.CheckOutliers();
    }
}