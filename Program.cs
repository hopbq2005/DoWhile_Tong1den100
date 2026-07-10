public class Program
{
    public static void Main(string[] args)
    {
        int i = 0;
        int sum = 0;
        do
        {
            sum += i;
            i++;
        }
        while (i <= 100);
        Console.WriteLine("Sum of numbers from 0 to 100 is: " + sum);
    }
}