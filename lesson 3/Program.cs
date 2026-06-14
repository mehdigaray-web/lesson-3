////EX1.
//Console.Write("Enter a number from 1 to 100: ");
//int n = int.Parse(Console.ReadLine());

//if (n < 1 || n > 100)
//    Console.WriteLine("Error: the number must be between 1 and 100.");
//else if (n % 3 == 0 && n % 5 == 0)
//    Console.WriteLine("Fizz Buzz");
//else if (n % 3 == 0)
//    Console.WriteLine("Fizz");
//else if (n % 5 == 0)
//    Console.WriteLine("Buzz");
//else
//    Console.WriteLine(n);


////EX2.
//Console.Write("Enter a number: ");
//double value = double.Parse(Console.ReadLine());

//Console.Write("Enter a percentage: ");
//double percent = double.Parse(Console.ReadLine());

//double result = value * percent / 100;
//Console.WriteLine($"{percent}% of {value} = {result}");


////EX3.
//Console.Write("Enter the 1st digit: ");
//int d1 = int.Parse(Console.ReadLine());

//Console.Write("Enter the 2nd digit: ");
//int d2 = int.Parse(Console.ReadLine());

//Console.Write("Enter the 3rd digit: ");
//int d3 = int.Parse(Console.ReadLine());

//Console.Write("Enter the 4th digit: ");
//int d4 = int.Parse(Console.ReadLine());

//int number = d1 * 1000 + d2 * 100 + d3 * 10 + d4;
//Console.WriteLine($"Composed number: {number}");


////EX4.
//Console.Write("Enter a six-digit number: ");
//int num = int.Parse(Console.ReadLine());

//if (num < 100000 || num > 999999)
//{
//    Console.WriteLine("Error: the number must be six digits long.");
//}
//else
//{
//    Console.Write("Enter the first position (1-6): ");
//    int pos1 = int.Parse(Console.ReadLine());

//    Console.Write("Enter the second position (1-6): ");
//    int pos2 = int.Parse(Console.ReadLine());

//    int d1 = num / 100000;
//    int d2 = num / 10000 % 10;
//    int d3 = num / 1000 % 10;
//    int d4 = num / 100 % 10;
//    int d5 = num / 10 % 10;
//    int d6 = num % 10;

//    int val1 = 0;
//    if (pos1 == 1) val1 = d1;
//    else if (pos1 == 2) val1 = d2;
//    else if (pos1 == 3) val1 = d3;
//    else if (pos1 == 4) val1 = d4;
//    else if (pos1 == 5) val1 = d5;
//    else if (pos1 == 6) val1 = d6;

//    int val2 = 0;
//    if (pos2 == 1) val2 = d1;
//    else if (pos2 == 2) val2 = d2;
//    else if (pos2 == 3) val2 = d3;
//    else if (pos2 == 4) val2 = d4;
//    else if (pos2 == 5) val2 = d5;
//    else if (pos2 == 6) val2 = d6;

//    if (pos1 == 1) d1 = val2;
//    else if (pos2 == 1) d1 = val1;

//    if (pos1 == 2) d2 = val2;
//    else if (pos2 == 2) d2 = val1;

//    if (pos1 == 3) d3 = val2;
//    else if (pos2 == 3) d3 = val1;

//    if (pos1 == 4) d4 = val2;
//    else if (pos2 == 4) d4 = val1;

//    if (pos1 == 5) d5 = val2;
//    else if (pos2 == 5) d5 = val1;

//    if (pos1 == 6) d6 = val2;
//    else if (pos2 == 6) d6 = val1;

//    int result = d1 * 100000 + d2 * 10000 + d3 * 1000 + d4 * 100 + d5 * 10 + d6;

//    Console.WriteLine($"Result: {result}");
//}


////EX5.
//Console.Write("Enter temperature: ");
//double temp = double.Parse(Console.ReadLine());

//Console.WriteLine("Choose conversion direction:");
//Console.WriteLine("1 — Fahrenheit to Celsius");
//Console.WriteLine("2 — Celsius to Fahrenheit");
//Console.Write("Your choice: ");
//int choice = int.Parse(Console.ReadLine());

//if (choice == 1)
//{
//    double celsius = (temp - 32) * 5 / 9;
//    Console.WriteLine($"{temp}°F = {celsius:F2}°C");
//}
//else if (choice == 2)
//{
//    double fahrenheit = temp * 9 / 5 + 32;
//    Console.WriteLine($"{temp}°C = {fahrenheit:F2}°F");
//}
//else
//{
//    Console.WriteLine("Error: invalid choice.");
//}


////EX6.
//Console.Write("Enter the first number: ");
//int a = int.Parse(Console.ReadLine());

//Console.Write("Enter the second number: ");
//int b = int.Parse(Console.ReadLine());

//if (a > b)
//{
//    int swap = a;
//    a = b;
//    b = swap;
//    Console.WriteLine($"Boundaries normalized: {a} — {b}");
//}

//Console.Write("Even numbers: ");
//for (int i = a; i <= b; i++)
//{
//    if (i % 2 == 0)
//        Console.Write(i + " ");
//}
//Console.WriteLine();
