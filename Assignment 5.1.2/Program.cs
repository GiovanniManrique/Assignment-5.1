Console.Write("Enter a number: ");

int number = int.Parse(Console.ReadLine()!);
int originalNumber = number;
int sum = 0;

while (number > 0)
{
    int digit = number % 10;
    sum += digit;
    number /= 10;
}

Console.WriteLine($"The sum of the digits of the number {originalNumber} is : {sum}");
