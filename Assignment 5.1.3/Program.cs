Console.Write("Enter integers separated by spaces or commas: ");

string input = Console.ReadLine() ?? string.Empty;
string[] values = input
    .Trim('[', ']')
    .Split([',', ' '], StringSplitOptions.RemoveEmptyEntries);

int[] nums = new int[values.Length];

for (int i = 0; i < values.Length; i++)
{
    nums[i] = int.Parse(values[i]);
}

bool containsDuplicate = false;

for (int i = 0; i < nums.Length; i++)
{
    for (int j = i + 1; j < nums.Length; j++)
    {
        if (nums[i] == nums[j])
        {
            containsDuplicate = true;
        }
    }
}

Console.WriteLine(containsDuplicate.ToString().ToLower());
