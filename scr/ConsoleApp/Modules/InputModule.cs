using System;

public static class InputModule
{
    public static int GetNumber(string prompt)
    {
        Console.Write(prompt);
        string input = Console.ReadLine();
        return Convert.ToInt32(input);
    }
}