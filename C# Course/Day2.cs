using System;
using System.Collections.Generic;

public class Day2
{
    public void Run()
    {
        int[] numbersArray = new int[5] { 1, 2, 3, 4, 5 };

        Console.WriteLine(numbersArray[0]);

        List<int> numberslist = new List<int>();

        numberslist.Add(1);
        numberslist.Insert(0, 69);
        //numberslist.RemoveAt(0);
        Console.WriteLine(numberslist.Contains(69)); // Output: True
        Console.WriteLine(numberslist.IndexOf(69)); // Output: 0


        foreach (int number in numberslist) {
            Console.WriteLine(number);
        }
    }
}
