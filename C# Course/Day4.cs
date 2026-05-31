using System;
using System.Collections.Generic;

public class Day4
{
    enum DaysOfWeek
    {
        Sunday, Monday, Tuesday, Wednesday, Thursday, Friday, Saturday
    }

    enum Direction
    {
        North, South, East, West
    }

    private string? _name;

    public string Name
    {
        get { return _name ?? string.Empty; }
        set
        {
            if (string.IsNullOrEmpty(value))
                _name = "Unknown";
            else
                _name = value;
        }
    }

    public static void Enum()
	{
		//Enums
        
		Direction myDirection = Direction.North;

		Console.WriteLine("My direction is: " + myDirection);
		
        Console.Write("Enter a number from 1-7: ");

        int dayNumber = int.Parse(Console.ReadLine() ?? string.Empty);

		DaysOfWeek day = ((DaysOfWeek)dayNumber - 1);

        Console.WriteLine("The day is: " + day);
			
}

    public void Properties()
    {
        Console.Write("Enter your name: ");
        Name = Console.ReadLine() ?? string.Empty;  // setter runs — checks if empty

        Console.WriteLine("Hello, " + Name + "!");  // getter runs
}

    public static void MultiDimensionalArray()
    {
        int[,] twodArray = new int[5,5]; 

        for (int  i = 0;  i <= twodArray.GetLength(0);  i++)
        {
            for (int j = 0; j <= twodArray.GetLength(1); j++)
            {
                Console.Write($"({i},{j})");
            }
        }
    }

}
