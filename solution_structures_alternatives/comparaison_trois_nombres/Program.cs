namespace comparaison_trois_nombres
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //declaration variables
            int a, b, c;

            //saisie
            Console.WriteLine("Entrez 3 nombres :");
            a = int.Parse(Console.ReadLine());
            b = int.Parse(Console.ReadLine());
            c = int.Parse(Console.ReadLine());

            //traitement

            if (a >= b)
            {
                if (b >= c)
                {
                    Console.WriteLine(a + " >= " + b + " >= " + c);
                }
                else
                {
                    if (a >= c)
                    {
                        Console.WriteLine(a + ">=" + c + ">=" + b);
                    }
                    else
                    {
                        Console.WriteLine(c + ">=" + a + ">=" + b);
                    }
                }
                
            }
            else
            {
                if (a >= c)
                {
                    Console.WriteLine(b + " >= " + a + " >= " + c);
                }
                else
                {
                    if (b >= c)
                    {
                        Console.WriteLine(b + " >= " + c + " >= " + a);
                    }
                    else
                    {
                        Console.WriteLine(c + " >= " + b + " >= " + a);
                    }
                }
            }
        }
    }
}
