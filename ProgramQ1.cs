namespace Homework2Q1;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Please input a letter grade: ");
        string input = Console.ReadLine().ToUpper();


        if (input == "A")
        {
            Console.WriteLine("GPA points : 4");
        }
        else if (input == "B")
        {
            Console.WriteLine("GPA points : 3");
        }
        else if (input == "C")
        {
            Console.WriteLine("GPA points : 2");
        }
        else if (input == "D")
        {
            Console.WriteLine("GPA point : 1");
        }
        else if (input == "F")
        {
            Console.WriteLine("GPA point : 0");
        }
        else
        {
            Console.WriteLine("Wrong Letter Grade!");
        }
    }
}
