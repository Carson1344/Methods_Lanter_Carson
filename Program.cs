namespace Methods_Lanter_Carson
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Please enter a whole number!");
            int x = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Please enter another whole number!");
            int y = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine(Multiply(x, y));

            Console.WriteLine("What is your name? ");
            string name = Console.ReadLine();
// Show saved name and goodbye message 
            WelcomeUser(name);

            Goodbye();
        }


        static int Multiply(int num1, int num2)
        {
            return num1 * num2;
        }

        static void WelcomeUser(string name)
        {//Greets user
            Console.WriteLine($"Hello, {name}! It is nice to meet you!");
         }

        static void Goodbye()
        { //Says good bye to user
        Console.WriteLine("have a wonderful day!");
        }
    }
}
