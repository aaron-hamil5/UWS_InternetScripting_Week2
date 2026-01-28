// See https://aka.ms/new-console-template for more information
Console.WriteLine("--WEEK _ EXERCISES--");  //TODO: Add week date
Console.WriteLine("Please seelct from the following options to view the exercise outcome:");
Console.WriteLine("1: NAME_HERE");  //TODO: Add Exercise name here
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
    //TODO: Add Exercise here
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