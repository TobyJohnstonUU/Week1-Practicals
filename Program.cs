
/*
* *Class name: Week 1 Practical
* Version 1
* Author: Toby Johnston
*/
void taskOne()
{
    String name = "0";
    int age = 0;
    Console.WriteLine("Please enter your name:");
    name = Convert.ToString(Console.ReadLine());
    Console.WriteLine("Please enter your age:");
    age = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine($"Hello {name}, in 5 years you will be {age += 5}");

}

void taskTwo()
{
    int age = 0;
    Console.WriteLine("Please enter your age: ");
    age = Convert.ToInt32(Console.ReadLine());
    if( age < 13 && age > 0)
    {
        Console.WriteLine("You are a child");
    }
    else if ( age >= 13 &&  age <= 19)
    {
        Console.WriteLine("You are a teenager");
    }
    else if ( age > 19 && age < 110)
    {
        Console.WriteLine("You are an adult");
    }
    else
    {
        Console.WriteLine("Please enter a valid age");
    }
}

void taskThree()
{
    int input = 0;
    Console.WriteLine("Please enter an integer: ");
    input = Convert.ToInt32(Console.ReadLine());
    if(input < 0)
    {
        Console.WriteLine("This is a negative number");
    }
    else if ( input > 0)
    {
        Console.WriteLine("This is a positive number");
    }
    else
    {
        Console.WriteLine("This number is zero");
    }
}

void taskFour()
{
    int year = 0;
    Console.WriteLine("Please enter a year: ");
    year = Convert.ToInt32(Console.ReadLine());
    if (year > 0 && (year % 4 == 0 && (year % 100 != 0 || year % 400 == 0)))
    {
        Console.WriteLine($"{year} is a leap year");
    }
    else if (year > 0)
    {
        Console.WriteLine($"{year} is not a leap year");
    }
    else
    {
        Console.WriteLine("Please enter a valid year above 0");
    }
}

void taskFive()
{
    int input = 0;
    Console.WriteLine("Please enter a number: ");
    input = Convert.ToInt32(Console.ReadLine());
    if (input % 2 == 0)
    {
        Console.WriteLine($"{input} is an even number");
    }
    else
    {
        Console.WriteLine($"{input} is an odd number");
    }
}

