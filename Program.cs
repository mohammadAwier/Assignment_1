// See https://aka.ms/new-console-template for more information
// Assignment_1_a

Console.WriteLine("Enter a number from 1-7: ");
var input = Console.ReadLine();

switch (input)
{
    case "1":
        Console.WriteLine("Saturday");
        break;

    case "2":
        Console.WriteLine("Sunday");
        break;

    case "3":
        Console.WriteLine("Monday");
        break;

    case "4":
        Console.WriteLine("Tuesday");
        break;

    case "5":
        Console.WriteLine("Wednesday");
        break;

    case "6":
        Console.WriteLine("Thursday");
        break;

    case "7":
        Console.WriteLine("Friday");
        break;

    default:
        Console.WriteLine("Invalid input");
        break;
}

// Assignment_1_b

Console.WriteLine("Enter month number: ");
var monthNumber = Console.ReadLine();

if (monthNumber == "1" || monthNumber == "3" || monthNumber == "5" || monthNumber == "7" || monthNumber == "8" || monthNumber == "10" || monthNumber == "12")
{
    Console.WriteLine("This month has 31 days");
}

else if (monthNumber == "4" || monthNumber == "6" || monthNumber == "9" || monthNumber == "11")
{
    Console.WriteLine("This month is 30 days");
}

else if (monthNumber == "2")
{
    Console.WriteLine("This month is 28 days");
}

else
{
    Console.WriteLine("Invalid Input");
}
