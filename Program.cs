using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        SortedSet<int> sortedSet = new SortedSet<int> { 1, 2, 3, 4, 5 };
        var range = sortedSet.GetViewBetween(int.MinValue, 3);

        sortedSet = new SortedSet<int>(range);
        Console.WriteLine(string.Join(", ", sortedSet)); // Output: 1, 2, 3
        Console.ReadKey();
    }
}