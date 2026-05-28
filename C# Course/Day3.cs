using System;

public class Day3
{
	public void Loops()
	{
		//while (true)
		//{
		//	Console.WriteLine("NIgger");
		//}	

		int[] numArray = new int[10];

        for (int i=0; i<10; i++)
        {
            numArray.SetValue(i, i);
			Console.WriteLine(numArray[i]);
        }

		foreach(int i in numArray)
		{
            Console.WriteLine(i);
        }

    }	

	public void	myclass()
	{
		MyClass class1 = new MyClass();
		class1.MyMethod("Prasum");
	}

	class MyClass
    {

        public void MyMethod(string Name)
        {
            Console.WriteLine($"Hello, {Name}!");
        }
    }
}		
