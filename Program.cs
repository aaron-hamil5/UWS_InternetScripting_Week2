// See https://aka.ms/new-console-template for more information
Console.WriteLine("--WEEK 2 EXERCISES--");
Console.WriteLine("Please seelct from the following options to view the exercise outcome:");
Console.WriteLine("1: Temperature Conversion");  //TODO: Add Exercise name here
Console.WriteLine("2: NAME_HERE");  //TODO: Add Exercise name here
Console.WriteLine("3: NAME_HERE");  //TODO: Add Exercise name here
Console.WriteLine("4: Quit");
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
    AnyKeyQuit();
}

static void Exercise1()
{
    Console.WriteLine("Create a console application that let's the end user enter a temperature in degrees Centigrade. Display the corresponding in degrees Fahrenheit.");
    Console.WriteLine("");
    //TODO: Add Exercise here
    Console.Write("Enter a temperature in Centigrade: ");
    Double tempC = Double.Parse(Console.ReadLine());
    Double tempF = 1.8 * tempC + 32;
    Console.WriteLine($"Fahrenheit: {tempF}");
    AnyKeyQuit();
}

static void Exercise2()
{
    //TODO: Add Exercise here
    AnyKeyQuit();
}

static void Exercise3()
{
    //TODO: Add Exercise here
    AnyKeyQuit();
}

static void AnyKeyQuit()
{
    Console.WriteLine("Press any key to quit...");
    Console.ReadKey();
}