// // See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, everyone!");

// string firstname= "Francis";
// string lastname = "Adedeji";

// Console.WriteLine($"My name is {firstname} {lastname}");

// int number1 = 12;
// int number2 = 8;
// //float number3 = 4.5f;
// double number4 = 3.4;

// float summ = number1 + number2 + (float)number4;

// Console.WriteLine($"The sum of the number is {summ}");


// string name = "    John Doe    ";
// Console.WriteLine($"Name before trim: '{name}'");

// string trimmedName = name.Trim();
// Console.WriteLine($"Name after trim: '{trimmedName}'");

// name = name.TrimStart();
// Console.WriteLine($"Name after TrimStart: '{name}'");

// name = name.TrimEnd();
// Console.WriteLine($"Name after TrimEnd: '{name}'");

// string friends = "Alice,Bob,Charlie,David";

// Console.WriteLine(friends);
// string newfriends = friends.Replace("Alice", "Francis");
// Console.WriteLine(newfriends);
// friends = newfriends;
// Console.WriteLine(friends); 

// Console.WriteLine(friends.Contains("Bob"));
// Console.WriteLine(friends.Length);

// Console.WriteLine(friends.StartsWith("F"));


// int a = 18;
// int b = 6;
// int c = a + b;
// Console.WriteLine(c);

// How to write a cast:
// double num = 12.5;
// float num2 = 35.7F;

// double sum = num + num2;
// Console.WriteLine($"{sum:F2}");

//decimal dec1 = 43.5M; // The M suffix indicates a decimal literal
// decimal dec2 = 12.3M;
// decimal decSum = dec1 + dec2;
// Console.WriteLine($"The answer to this is {decSum}");
// Console.WriteLine($"The answer to this is {decSum:F3}");


// Braching, ifs statements

// int a = 5;
// int b = 6;

// if (a +b > 10)
//     Console.WriteLine("The sum is greater than 10");

// if (a + b == 11)
// {
//     Console.WriteLine($"The sum is equal to {a +b}");
// }
// else
// {
//     Console.WriteLine("The sum is less than 11");
// }

int counter = 0;
do
{
    Console.WriteLine($"Counter value is {counter}");
    counter++;  
}
while (counter < 5);