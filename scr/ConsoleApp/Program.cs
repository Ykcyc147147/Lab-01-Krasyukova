using System;

class Program
{
    static void Main(string[] args)
    {
        // 1. Ввод данных через InputModule
        int choice = InputModule.GetNumber("Введите 1 для вывода таблицы умножения: ");

        // 2. Проверка через ValidationModule
        if (ValidationModule.IsValidChoice(choice))
        {
            // 3. Обработка и вывод через ProcessingModule
            ProcessingModule.ShowMultiplicationTable();
        }
        else
        {
            Console.WriteLine("Ошибка: нужно ввести число 1");
        }
    }
}