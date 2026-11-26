namespace equation_ax_b
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //declaration
            double a, b, resultat;

            //saisie
            Console.WriteLine("Saisissez 2 nombres a et b");
            a = double.Parse(Console.ReadLine());
            b = double.Parse(Console.ReadLine());

            //traitement
            if (a == 0)
            {
                if (b == 0)
                {
                    Console.WriteLine("Equation ax + b = 0 indeterminee");
                }
                else
                {
                    Console.WriteLine("Equation ax + b = 0 impossible");
                }
            }
            else
            {
                resultat = -b / a;
                Console.WriteLine("Le resultat de l'equation " + a + "x" + "+" + b + "= 0 est x = " + resultat);
            }
        }
    }
}
