namespace Topic_7._2___For_loop_assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Ashlyn Wright
            //7.2 For loop assignment

            //Assignment 1

            for (int i = 10; i >= 1; i--)
            {
                Console.WriteLine(i);
            }
            Console.WriteLine("Blast off!");



            //Assignment 2

            Console.WriteLine("Counting down by 2s from -10 to 10:");

            Console.WriteLine("X\tY");
            Console.WriteLine("--------------");


            for (int i = -10; i <= 10;)
            {
                Console.WriteLine(i + "\t" + i * i);
                i += 2;
            }



            //Assignment 3

            Console.WriteLine("What is your name?");
            string name = Console.ReadLine();

            if (name == "Aldworth")
            {
                for (int i = 1; i <= 5; i++)
                {
                    Console.WriteLine($"{i}. Hello, {name}!");
                }
            }
            else
            {
                for (int i = 1; i <= 10; i++)
                {
                    Console.WriteLine($"{i}. Hello, {name}!");
                }
            }

            //Assignment 3 Challenge


            Console.WriteLine("What is your name?");
            string cname = Console.ReadLine();

            for (int i = 1; i <= 10; i++)
                {
                if (cname == "Aldworth" && i <= 5)
                    Console.WriteLine($"{i}. Hello, {cname}!");
                else if (cname != "Aldworth")
                    Console.WriteLine($"{i}. Hello, {cname}!");
            }

        }
    }
}
