namespace Homework2;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Please input the first number: ");
        int num1 = Convert.ToInt16(Console.ReadLine());

        Console.WriteLine("Please input the second number: ");
        int num2 = Convert.ToInt16(Console.ReadLine());

        Console.WriteLine("Please input the third number: ");
        int num3 = Convert.ToInt16(Console.ReadLine());

        int smallest;

        smallest = num1; //assume num1 is the smallest initially
        if (num2 < smallest)
        {
            smallest = num2;
        }
        if (num3 < smallest)
        {
            smallest = num3;
        }

        Console.WriteLine("The smallest value is: " + smallest);
    }
}
