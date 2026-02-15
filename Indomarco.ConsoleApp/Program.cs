Console.Write("Input text: ");
string input = Console.ReadLine() ?? "";

string reversed = new string(input.Reverse().ToArray());

bool isPalindrome = input.Equals(reversed, StringComparison.OrdinalIgnoreCase);

Console.WriteLine(isPalindrome);
