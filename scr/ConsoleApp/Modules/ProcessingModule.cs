using System;

public static class ProcessingModule
{
    public static void ShowMultiplicationTable()
    {
        Console.WriteLine("             “¿¡À»÷¿ ”ÃÕŒ∆≈Õ»ﬂ");
        Console.WriteLine("  ");

        for (int i = 1; i <= 9; i++)
        {
            if (i <= 4)
            {
                Console.WriteLine($" 1 x {i} = {1 * i}      2 x {i} = {2 * i}       3 x {i} = {3 * i}");
            }
            else
                Console.WriteLine($" 1 x {i} = {1 * i}      2 x {i} = {2 * i}      3 x {i} = {2 * i}");
        }

        Console.WriteLine(" ");

        for (int i = 1; i <= 9; i++)
        {
            if (i == 2)
                Console.WriteLine($" 4 x {i} = {4 * i}      5 x {i} = {5 * i}      6 x {i} = {6 * i}");
            else if (i < 2)
                Console.WriteLine($" 4 x {i} = {4 * i}      5 x {i} = {5 * i}       6 x {i} = {6 * i}");
            else
                Console.WriteLine($" 4 x {i} = {4 * i}     5 x {i} = {5 * i}      6 x {i} = {6 * i}");
        }

        Console.WriteLine(" ");

        for (int i = 1; i <= 9; i++)
        {
            if (i == 1)
                Console.WriteLine($" 7 x {i} = {7 * i}      8 x {i} = {8 * i}       9 x {i} = {9 * i}");
            else
                Console.WriteLine($" 7 x {i} = {7 * i}     8 x {i} = {8 * i}      9 x {i} = {9 * i}");
        }
    }
}