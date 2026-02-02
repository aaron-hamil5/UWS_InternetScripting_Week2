// See https://aka.ms/new-console-template for more information
using System.Data;
using System.Diagnostics.CodeAnalysis;

Console.WriteLine("--WEEK 2 EXERCISES--");
Console.WriteLine("Please seelct from the following options to view the exercise outcome:");
Console.WriteLine("1: Temperature Conversion");
Console.WriteLine("2: Draw Rectangle");
Console.WriteLine("3: Countdown");  
Console.WriteLine("4: Sum");
Console.WriteLine("5: Quit");
Console.WriteLine("Created by: Aaron Hamilton | Banner ID:B00869530");
Console.WriteLine("");
Console.Write("Select an option: ");
String choice = Console.ReadLine();

if (choice == "1")
{
    Exercise1();
} else if (choice == "2")
{
    Exercise2();
}else if (choice == "3")
{
    Exercise3();
}else if (choice == "4")
{
    Exercise4();
}else if (choice == "5")
{
    AnyKeyQuit();
}

static void Exercise1()
{
    Console.WriteLine("Create a console application that let's the end user enter a temperature in degrees Centigrade. Display the corresponding in degrees Fahrenheit.");
    Console.WriteLine("");
    Console.Write("Enter a temperature in Centigrade: ");
    Double tempC = Double.Parse(Console.ReadLine());
    Double tempF = 1.8 * tempC + 32;
    Console.WriteLine($"Fahrenheit: {tempF}");
    AnyKeyQuit();
}

static void Exercise2()
{
    Console.WriteLine("Create a console application that lets the end-user draw a simple rectangle using the star (*) character. Prompt the end user to specify the number of rows and columns to use.");
    Console.WriteLine("");

    Console.Write("Numbers of Rows: ");
    Int32 row = Int32.Parse(Console.ReadLine());
    Console.Write("Numbers of Columns: ");
    Int32 columns = Int32.Parse(Console.ReadLine());;
    for (Int32 i = 1; i <= columns; i++)
    {
        for (Int32 x = 1; x <= row; x++)
        {
            Console.Write("*");
        }
        Console.WriteLine();
    }
    AnyKeyQuit();
}

static void Exercise3()
{
    Console.WriteLine("Create a console application that countdowns from 10 to 1 in real-time in steps of 1 second.");
    Console.WriteLine();
    for (Int32 i = 10 ; i >= 0; i--)
    {
        Console.WriteLine($"{i}");
        Thread.Sleep(1000);
    }
    AnyKeyQuit();
}

static void Exercise4()
{
    Console.WriteLine("Create a console application that prompts the end user to enter a simple random sum. Keep prompting the end user for an answer until the correct answer is given.");
    Console.WriteLine();

    Random rdm = new Random();
    Int32 val1 = rdm.Next(0,25);
    Int32 val2 = rdm.Next(0,25);

    Int32 answer = val1 + val2;

    Int32 response = 0;

    while (response != answer)
    {
        Console.Write($"What is {val1} + {val2}: ");
        response = Int32.Parse(Console.ReadLine());
        if (response != answer)
        {
            Console.WriteLine("Oh no, let's try again. . .");
        } else
        {
            Console.WriteLine("Well done! You got it!");
            break;
        }
    }
    AnyKeyQuit();
}

static void AnyKeyQuit()
{
    Console.WriteLine("Press any key to quit...");
    Console.ReadKey();
}