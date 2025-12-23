using System.Text;

Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("Введіть число для перевірки на паліндром:");
int input = Convert.ToInt32(Console.ReadLine());
bool result = IsPalindrome(input);
if (result)
{
    Console.WriteLine("Це паліндром");
}
else
{
    Console.WriteLine("Це не паліндром");
}
static bool IsPalindrome(int x)
{
    if (x < 0)
    {
        return false;
    }
    int reverse = 0;
    int number = x;
    while (number != 0)
    {
        reverse = reverse * 10 + number % 10;
        number = number / 10;
    }
    return (reverse == x);
}