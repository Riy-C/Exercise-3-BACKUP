using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RenoTrackerWebApp.Model
{
    public static class Utilities
    {
        public static bool IsNonZeroPositive(int value)
        {
            bool flag = true;
            if (value <= 0)
            {
                flag = false;
            }
            return flag;
        }

        public static bool MeetsMinimumCriteria(int value, int criteria)
        {
            bool flag = true;
            if (value < criteria)
            {
                flag = false;
            }
            return flag;
        }

    //    // csv I/O methods
    //    public static List<string[]> LoadFromCSV(string filePath, char delimiter = ',')
    //    {
    //        if (!File.Exists(filePath))
    //        {
    //            throw new FileNotFoundException($"The file at path [{filePath}] was not found.");
    //        }

    //        var data = new List<string[]>();
    //        using (var reader = new StreamReader(filePath))
    //        {
    //            while (!reader.EndOfStream)
    //            {
    //                var line = reader.ReadLine();
    //                if (!string.IsNullOrWhiteSpace(line))
    //                {
    //                    var values = line.Split(delimiter);
    //                    data.Add(values);
    //                }
    //            }
    //        }

    //        return data;
    //    }

    //    public static void WriteToCSV(string filePath, List<string[]> data, char delimiter = ',', bool append = false)
    //    {
    //        using (var writer = new StreamWriter(filePath, append))
    //        {
    //            foreach (var row in data)
    //            {
    //                var line = string.Join(delimiter, row);
    //                writer.WriteLine(line);
    //            }
    //        }
    //    }

    //    public static void AppendToCSV(string filePath, string[] row, char delimiter = ',')
    //    {
    //        WriteToCSV(filePath, new List<string[]> { row }, delimiter, append: true);
    //    }
    }
}