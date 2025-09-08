namespace DebugDemoCSharp_62;

class Program
{
    static void Main(string[] args)
    {
        //compile time errors
        //int number = "hey";
        
        //runtime errors
        //throw exceptions

        // Console.WriteLine("Give me a number:");
        //
        // var userInput = int.Parse(Console.ReadLine());
        //
        // Console.WriteLine(userInput);

        // var numbers = new int[] { 1, 2, 3, 4, 5 };
        //
        // Console.WriteLine(numbers[15]);
        
        //logical errors
        var name = "Seth";
        var age = 31;

        Console.WriteLine($"Hello my name is {age} and I am {name} years old.");

        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine(i);
        }
    }
}
