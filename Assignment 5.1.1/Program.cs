Console.Write("Enter an integer: ");

int number = int.Parse(Console.ReadLine()!);
string originalNumber = number.ToString();
string reversedNumber = "";

for (int i = originalNumber.Length - 1; i >= 0; i--)
{
    reversedNumber += originalNumber[i];
}

bool isPalindrome = originalNumber == reversedNumber;

Console.WriteLine(isPalindrome.ToString().ToLower());
