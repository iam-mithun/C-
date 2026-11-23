using System;

class Program
{
    public static void Main(string[] args)
    {
        // To create a list, we can use the List<Type>.
        List<int> firstList = new List<int> { 1, 2, 3, 4, 5 };


        // To add elements to the list, use the Add method.
        firstList.Add(10);
        firstList.Add(20);

        // To remove an element, use the Remove method.
        firstList.Remove(3);  //=> Removes the first occurence of 3.

        int first = firstList[2];

        for(int i = 0; i < firstList.Count; i++)
        {
            Console.WriteLine(firstList[i]);
        }

        // fixed size of List
        List<int> fixedSizeList = new List<int>(3); // Allows only 10 values
        fixedSizeList.Add(20);
        fixedSizeList.Add(10);
        fixedSizeList.Add(5);
        fixedSizeList.Add(1);
        fixedSizeList.Add(0);




        





    }
}