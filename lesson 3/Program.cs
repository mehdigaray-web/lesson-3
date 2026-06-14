//int[] numbers = { 5, -3, 8, 12, -7, 0, 4, 19, -1, 6 };

//Console.Write("Array: ");
//for (int i = 0; i < numbers.Length; i++)
//    Console.Write(numbers[i] + " ");
//Console.WriteLine();

//int sum = 0;
//for (int i = 0; i < numbers.Length; i++)
//    sum += numbers[i];
//Console.WriteLine("Sum: " + sum);

//double average = (double)sum / numbers.Length;
//Console.WriteLine("Average: " + average);

//int min = numbers[0];
//for (int i = 1; i < numbers.Length; i++)
//    if (numbers[i] < min)
//        min = numbers[i];
//Console.WriteLine("Min: " + min);

//int max = numbers[0];
//for (int i = 1; i < numbers.Length; i++)
//    if (numbers[i] > max)
//        max = numbers[i];
//Console.WriteLine("Max: " + max);

//int evenCount = 0;
//int oddCount = 0;
//for (int i = 0; i < numbers.Length; i++)
//{
//    if (numbers[i] % 2 == 0)
//        evenCount++;
//    else
//        oddCount++;
//}
//Console.WriteLine("Even count: " + evenCount);
//Console.WriteLine("Odd count: " + oddCount);

//////////////////////////////////////////////
//////////////////////////////////////////////

//int[] numbers = { 5, -3, 8, 12, -7, 0, 4, 19, -1, 6 };

//Console.WriteLine("Array: " + string.Join(" ", numbers));
//Console.WriteLine("Sum: " + numbers.Sum());
//Console.WriteLine("Average: " + numbers.Average());
//Console.WriteLine("Min: " + numbers.Min());
//Console.WriteLine("Max: " + numbers.Max());

//int evenCount = 0;
//int oddCount = 0;
//for (int i = 0; i < numbers.Length; i++)
//{
//    if (numbers[i] % 2 == 0)
//        evenCount++;
//    else
//        oddCount++;
//}
//Console.WriteLine("Even count: " + evenCount);
//Console.WriteLine("Odd count: " + oddCount);
//////////////////////////////////////////////
//////////////////////////////////////////////
//Random rand = new Random();
//int[] numbers = new int[15];
//for (int i = 0; i < numbers.Length; i++)
//    numbers[i] = rand.Next(-10, 11);

//Console.Write("Original array: ");
//for (int i = 0; i < numbers.Length; i++)
//    Console.Write(numbers[i] + " ");
//Console.WriteLine();

//int positiveCount = 0;
//int negativeCount = 0;
//int zeroCount = 0;
//for (int i = 0; i < numbers.Length; i++)
//{
//    if (numbers[i] > 0) positiveCount++;
//    else if (numbers[i] < 0) negativeCount++;
//    else zeroCount++;
//}
//Console.WriteLine("Positive: " + positiveCount);
//Console.WriteLine("Negative: " + negativeCount);
//Console.WriteLine("Zero: " + zeroCount);

//for (int i = 0; i < numbers.Length; i++)
//    if (numbers[i] < 0)
//        numbers[i] = 0;

//int maxIndex = 0;
//for (int i = 1; i < numbers.Length; i++)
//    if (numbers[i] > numbers[maxIndex])
//        maxIndex = i;
//Console.WriteLine("Index of first max (" + numbers[maxIndex] + "): " + maxIndex);

//Console.Write("Result array: ");
//for (int i = 0; i < numbers.Length; i++)
//    Console.Write(numbers[i] + " ");
//Console.WriteLine();

//////////////////////////////////////////////
//////////////////////////////////////////////
//Random rand = new Random();
//int[] numbers = new int[15];
//for (int i = 0; i < numbers.Length; i++)
//    numbers[i] = rand.Next(-10, 11);

//Console.WriteLine("Original array: " + string.Join(" ", numbers));

//int positiveCount = 0;
//int negativeCount = 0;
//int zeroCount = 0;
//for (int i = 0; i < numbers.Length; i++)
//{
//    if (numbers[i] > 0) positiveCount++;
//    else if (numbers[i] < 0) negativeCount++;
//    else zeroCount++;
//}
//Console.WriteLine("Positive: " + positiveCount);
//Console.WriteLine("Negative: " + negativeCount);
//Console.WriteLine("Zero: " + zeroCount);

//for (int i = 0; i < numbers.Length; i++)
//    if (numbers[i] < 0)
//        numbers[i] = 0;

//int max = numbers.Max();
//int maxIndex = Array.IndexOf(numbers, max);
//Console.WriteLine("Index of first max (" + max + "): " + maxIndex);

//Console.WriteLine("Result array: " + string.Join(" ", numbers));
//////////////////////////////////////////////
//////////////////////////////////////////////
//int[] numbers = { 3, 7, 1, 9, 4, 6, 2, 8, 5, 10 };

//Console.Write("Original array: ");
//for (int i = 0; i < numbers.Length; i++)
//    Console.Write(numbers[i] + " ");
//Console.WriteLine();

//int firstBefore = numbers[0];

//for (int i = 0; i < numbers.Length / 2; i++)
//{
//    int tmp = numbers[i];
//    numbers[i] = numbers[numbers.Length - 1 - i];
//    numbers[numbers.Length - 1 - i] = tmp;
//}

//Console.Write("Reversed array: ");
//for (int i = 0; i < numbers.Length; i++)
//    Console.Write(numbers[i] + " ");
//Console.WriteLine();

//Console.WriteLine("First element before: " + firstBefore);
//Console.WriteLine("First element after: " + numbers[0]);

//if (firstBefore != numbers[0])
//    Console.WriteLine("The first element has changed.");
//else
//    Console.WriteLine("The first element has not changed.");
//////////////////////////////////////////////
//////////////////////////////////////////////
//int[] numbers = { 3, 7, 1, 9, 4, 6, 2, 8, 5, 10 };

//Console.WriteLine("Original array: " + string.Join(" ", numbers));

//int firstBefore = numbers[0];

//Array.Reverse(numbers);

//Console.WriteLine("Reversed array: " + string.Join(" ", numbers));

//Console.WriteLine("First element before: " + firstBefore);
//Console.WriteLine("First element after: " + numbers[0]);

//if (firstBefore != numbers[0])
//    Console.WriteLine("The first element has changed.");
//else
//    Console.WriteLine("The first element has not changed.");
