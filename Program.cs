using System;

class Program
{
    static void Main(string[] args)
    {
        // ASCII Art Header
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine(@"   _____                                                            __      ________
  /  _  \   ______ ______ ____   ______ ______ _____   ____   _____/  |_   /  _____/
 /  /_\  \ /  ___//  ___// __ \ /  ___//  ___//     \_/ __ \ /    \   __\ /   __  \ 
/    |    \\___ \ \___ \\  ___/ \___ \ \___ \|  Y Y  \  ___/|   |  \  |   \  |__\  \
\____|__  /____  >____  >\___  >____  >____  >__|_|  /\___  >___|  /__|    \_____  /
        \/     \/     \/     \/     \/     \/      \/     \/     \/              \/ 
");
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("==============================================");
        Console.WriteLine("         C# STUDENT INFORMATION APP          ");
        Console.WriteLine("==============================================\n");
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write("Enter student name: ");
        Console.ResetColor();
        string name = Console.ReadLine();

        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write("Enter student number (e.g., 0000-00000-MN-0): ");
        Console.ResetColor();
        string studentNumber = Console.ReadLine();

        Student student = new Student
        {
            Name = name,
            StudentNumber = studentNumber
        };

        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine($"\nHello {student.Name}! 👋 Welcome to C#.\n");
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("========== STUDENT INFORMATION ==========");
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine($"Name           : {student.Name}");
        Console.WriteLine($"Student Number : {student.StudentNumber}");
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("=========================================");
        Console.ResetColor();

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}
